using System;
using System.Drawing;
using System.Windows.Forms;

namespace LibrarySystem
{
    public class BookForm : Form
    {
        private TextBox txtTitle;
        private TextBox txtAuthor;
        private TextBox txtISBN;
        private TextBox txtYear;
        private ComboBox cmbCategory;
        private Button btnSave;
        private Button btnCancel;

        private DataGridViewRow editRow = null;

        public BookForm()
        {
            InitializeForm();
        }

        public BookForm(DataGridViewRow row)
        {
            this.editRow = row;
            InitializeForm();
            LoadDataForEdit();
        }

        private void InitializeForm()
        {
            this.txtTitle = new TextBox();
            this.txtAuthor = new TextBox();
            this.txtISBN = new TextBox();
            this.txtYear = new TextBox();
            this.cmbCategory = new ComboBox();
            this.btnSave = new Button();
            this.btnCancel = new Button();

            this.SuspendLayout();

            // Form
            this.Text = editRow == null ? "Yangi Kitob Qo'shish" : "Kitobni Tahrirlash";
            this.ClientSize = new Size(500, 400);
            this.BackColor = Color.White;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            // Title
            Label lblTitle = new Label();
            lblTitle.Text = editRow == null ? "📚 YANGI KITOB" : "✏️ KITOBNI TAHRIRLASH";
            lblTitle.Font = new Font("Arial", 16F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(0, 51, 153);
            lblTitle.Location = new Point(120, 20);
            lblTitle.Size = new Size(250, 35);
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            this.Controls.Add(lblTitle);

            int yPos = 70;
            int labelX = 50;
            int controlX = 180;
            int controlWidth = 250;

            // Kitob nomi
            CreateLabel("Kitob nomi:", labelX, yPos);
            this.txtTitle.Location = new Point(controlX, yPos);
            this.txtTitle.Size = new Size(controlWidth, 25);
            this.txtTitle.Font = new Font("Arial", 10F);
            this.Controls.Add(this.txtTitle);
            yPos += 40;

            // Muallif
            CreateLabel("Muallif:", labelX, yPos);
            this.txtAuthor.Location = new Point(controlX, yPos);
            this.txtAuthor.Size = new Size(controlWidth, 25);
            this.txtAuthor.Font = new Font("Arial", 10F);
            this.Controls.Add(this.txtAuthor);
            yPos += 40;

            // ISBN
            CreateLabel("ISBN:", labelX, yPos);
            this.txtISBN.Location = new Point(controlX, yPos);
            this.txtISBN.Size = new Size(controlWidth, 25);
            this.txtISBN.Font = new Font("Arial", 10F);
            this.txtISBN.Text = "978-";
            this.Controls.Add(this.txtISBN);
            yPos += 40;

            // Kategoriya
            CreateLabel("Kategoriya:", labelX, yPos);
            this.cmbCategory.Location = new Point(controlX, yPos);
            this.cmbCategory.Size = new Size(controlWidth, 25);
            this.cmbCategory.Font = new Font("Arial", 10F);
            this.cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbCategory.Items.AddRange(new string[] {
                "Dasturlash",
                "Adabiyot",
                "Fan",
                "Tarix",
                "Falsafa",
                "Psixologiya",
                "Biznes",
                "San'at",
                "Informatika",
                "Tillar"
            });
            this.cmbCategory.SelectedIndex = 0;
            this.Controls.Add(this.cmbCategory);
            yPos += 40;

            // Nashr yili
            CreateLabel("Nashr yili:", labelX, yPos);
            this.txtYear.Location = new Point(controlX, yPos);
            this.txtYear.Size = new Size(controlWidth, 25);
            this.txtYear.Font = new Font("Arial", 10F);
            this.txtYear.Text = DateTime.Now.Year.ToString();
            this.Controls.Add(this.txtYear);
            yPos += 60;

            // Save Button
            this.btnSave.Text = "💾 SAQLASH";
            this.btnSave.Font = new Font("Arial", 12F, FontStyle.Bold);
            this.btnSave.Location = new Point(120, yPos);
            this.btnSave.Size = new Size(120, 45);
            this.btnSave.BackColor = Color.FromArgb(40, 167, 69);
            this.btnSave.ForeColor = Color.White;
            this.btnSave.FlatStyle = FlatStyle.Flat;
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.Cursor = Cursors.Hand;
            this.btnSave.Click += BtnSave_Click;
            this.Controls.Add(this.btnSave);

            // Cancel Button
            this.btnCancel.Text = "❌ BEKOR QILISH";
            this.btnCancel.Font = new Font("Arial", 12F, FontStyle.Bold);
            this.btnCancel.Location = new Point(260, yPos);
            this.btnCancel.Size = new Size(140, 45);
            this.btnCancel.BackColor = Color.FromArgb(220, 53, 69);
            this.btnCancel.ForeColor = Color.White;
            this.btnCancel.FlatStyle = FlatStyle.Flat;
            this.btnCancel.FlatAppearance.BorderSize = 0;
            this.btnCancel.Cursor = Cursors.Hand;
            this.btnCancel.Click += BtnCancel_Click;
            this.Controls.Add(this.btnCancel);

            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private void CreateLabel(string text, int x, int y)
        {
            Label label = new Label();
            label.Text = text;
            label.Font = new Font("Arial", 10F, FontStyle.Bold);
            label.Location = new Point(x, y);
            label.Size = new Size(120, 25);
            label.TextAlign = ContentAlignment.MiddleLeft;
            this.Controls.Add(label);
        }

        private void LoadDataForEdit()
        {
            if (editRow != null)
            {
                txtTitle.Text = editRow.Cells["Title"].Value?.ToString() ?? "";
                txtAuthor.Text = editRow.Cells["Author"].Value?.ToString() ?? "";
                txtISBN.Text = editRow.Cells["ISBN"].Value?.ToString() ?? "978-";
                txtYear.Text = editRow.Cells["Year"].Value?.ToString() ?? DateTime.Now.Year.ToString();

                string category = editRow.Cells["Category"].Value?.ToString() ?? "Dasturlash";
                cmbCategory.SelectedItem = category;
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            // Validatsiya
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("❌ Kitob nomini kiriting!", "Xato",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTitle.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtAuthor.Text))
            {
                MessageBox.Show("❌ Muallif nomini kiriting!", "Xato",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAuthor.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtISBN.Text) || txtISBN.Text == "978-")
            {
                MessageBox.Show("❌ ISBN raqamini kiriting!", "Xato",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtISBN.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtYear.Text))
            {
                MessageBox.Show("❌ Nashr yilini kiriting!", "Xato",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtYear.Focus();
                return;
            }

            if (!int.TryParse(txtYear.Text, out int year) || year < 1000 || year > DateTime.Now.Year)
            {
                MessageBox.Show("❌ To'g'ri nashr yilini kiriting!", "Xato",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtYear.Focus();
                return;
            }

            // Ma'lumotlarni saqlash
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        // Public metodlar
        public string BookTitle => txtTitle.Text.Trim();
        public string Author => txtAuthor.Text.Trim();
        public string ISBN => txtISBN.Text.Trim();
        public string Category => cmbCategory.SelectedItem?.ToString() ?? "Dasturlash";
        public string Year => txtYear.Text.Trim();
    }
}