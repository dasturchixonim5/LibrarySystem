using System;
using System.Drawing;
using System.Windows.Forms;

namespace LibrarySystem
{
    public class BorrowForm : Form
    {
        private TextBox txtStudentName;
        private TextBox txtStudentID;
        private DateTimePicker dtpDueDate;
        private Button btnConfirm;
        private Button btnCancel;
        private string bookTitle;

        public BorrowForm(string bookTitle)
        {
            this.bookTitle = bookTitle;
            InitializeForm();
        }

        private void InitializeForm()
        {
            this.txtStudentName = new TextBox();
            this.txtStudentID = new TextBox();
            this.dtpDueDate = new DateTimePicker();
            this.btnConfirm = new Button();
            this.btnCancel = new Button();

            this.SuspendLayout();

            // Form
            this.Text = "Kitob Ijara Berish";
            this.ClientSize = new Size(400, 300);
            this.BackColor = Color.White;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;

            // Title
            Label lblTitle = new Label();
            lblTitle.Text = "📖 KITOB IJARA BERISH";
            lblTitle.Font = new Font("Arial", 16F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(0, 51, 153);
            lblTitle.Location = new Point(70, 20);
            lblTitle.Size = new Size(260, 30);
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            this.Controls.Add(lblTitle);

            // Kitob nomi
            Label lblBook = new Label();
            lblBook.Text = $"Kitob: {bookTitle}";
            lblBook.Font = new Font("Arial", 11F, FontStyle.Bold);
            lblBook.Location = new Point(20, 60);
            lblBook.Size = new Size(360, 25);
            lblBook.TextAlign = ContentAlignment.MiddleCenter;
            this.Controls.Add(lblBook);

            int yPos = 100;
            int labelX = 30;
            int controlX = 150;
            int controlWidth = 220;

            // Talaba ismi
            CreateLabel("Talaba ismi:", labelX, yPos);
            this.txtStudentName.Location = new Point(controlX, yPos);
            this.txtStudentName.Size = new Size(controlWidth, 25);
            this.txtStudentName.Font = new Font("Arial", 10F);
            this.Controls.Add(this.txtStudentName);
            yPos += 40;

            // Talaba ID raqami
            CreateLabel("Talaba ID:", labelX, yPos);
            this.txtStudentID.Location = new Point(controlX, yPos);
            this.txtStudentID.Size = new Size(controlWidth, 25);
            this.txtStudentID.Font = new Font("Arial", 10F);
            this.txtStudentID.Text = "T-";
            this.Controls.Add(this.txtStudentID);
            yPos += 40;

            // Qaytarish muddati
            CreateLabel("Qaytarish muddati:", labelX, yPos);
            this.dtpDueDate.Location = new Point(controlX, yPos);
            this.dtpDueDate.Size = new Size(controlWidth, 25);
            this.dtpDueDate.Font = new Font("Arial", 10F);
            this.dtpDueDate.Format = DateTimePickerFormat.Short;
            this.dtpDueDate.Value = DateTime.Now.AddDays(14);
            this.dtpDueDate.MinDate = DateTime.Today.AddDays(1);
            this.dtpDueDate.MaxDate = DateTime.Today.AddDays(90);
            this.Controls.Add(this.dtpDueDate);
            yPos += 60;

            // Confirm Button
            this.btnConfirm.Text = "✅ TASDIQLASH";
            this.btnConfirm.Font = new Font("Arial", 12F, FontStyle.Bold);
            this.btnConfirm.Location = new Point(80, yPos);
            this.btnConfirm.Size = new Size(140, 40);
            this.btnConfirm.BackColor = Color.FromArgb(40, 167, 69);
            this.btnConfirm.ForeColor = Color.White;
            this.btnConfirm.FlatStyle = FlatStyle.Flat;
            this.btnConfirm.FlatAppearance.BorderSize = 0;
            this.btnConfirm.Cursor = Cursors.Hand;
            this.btnConfirm.Click += BtnConfirm_Click;
            this.Controls.Add(this.btnConfirm);

            // Cancel Button
            this.btnCancel.Text = "❌ BEKOR QILISH";
            this.btnCancel.Font = new Font("Arial", 12F, FontStyle.Bold);
            this.btnCancel.Location = new Point(230, yPos);
            this.btnCancel.Size = new Size(140, 40);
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

        private void BtnConfirm_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtStudentName.Text))
            {
                MessageBox.Show("❌ Talaba ismini kiriting!", "Xato",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtStudentName.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtStudentID.Text) || txtStudentID.Text == "T-")
            {
                MessageBox.Show("❌ Talaba ID raqamini kiriting!", "Xato",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtStudentID.Focus();
                return;
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        // Public metodlar
        public string StudentName => txtStudentName.Text.Trim();
        public string StudentID => txtStudentID.Text.Trim();
        public DateTime DueDate => dtpDueDate.Value;
    }
}