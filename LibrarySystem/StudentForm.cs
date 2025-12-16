using System;
using System.Drawing;
using System.Windows.Forms;

namespace LibrarySystem
{
    public class StudentForm : Form
    {
        private DataGridView dgvBooks;
        private Button btnSearchBooks;
        private Button btnMyBorrows;
        private Button btnBack;
        private TextBox txtSearch;

        public StudentForm()
        {
            InitializeForm();
            LoadData();
        }

        private void InitializeForm()
        {
            this.dgvBooks = new DataGridView();
            this.btnSearchBooks = new Button();
            this.btnMyBorrows = new Button();
            this.btnBack = new Button();
            this.txtSearch = new TextBox();

            ((System.ComponentModel.ISupportInitialize)(this.dgvBooks)).BeginInit();
            this.SuspendLayout();

            // Form
            this.Text = "Talaba Paneli";
            this.ClientSize = new Size(1000, 700);
            this.BackColor = Color.White;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            // Title
            Label lblTitle = new Label();
            lblTitle.Text = "🎓 TALABA PANELI";
            lblTitle.Font = new Font("Arial", 22F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(255, 140, 0);
            lblTitle.Location = new Point(340, 20);
            lblTitle.Size = new Size(320, 40);
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            this.Controls.Add(lblTitle);

            // Search
            Label lblSearch = new Label();
            lblSearch.Text = "🔍 Kitob qidirish:";
            lblSearch.Font = new Font("Arial", 11F, FontStyle.Bold);
            lblSearch.Location = new Point(30, 80);
            lblSearch.Size = new Size(120, 25);
            this.Controls.Add(lblSearch);

            // Search TextBox
            this.txtSearch.Font = new Font("Arial", 11F);
            this.txtSearch.Location = new Point(150, 78);
            this.txtSearch.Size = new Size(670, 30);
            this.txtSearch.ForeColor = Color.Gray;
            this.txtSearch.Text = "Kitob nomi, muallif yoki kategoriya...";
            this.txtSearch.Enter += (s, e) => {
                if (txtSearch.Text == "Kitob nomi, muallif yoki kategoriya...")
                {
                    txtSearch.Text = "";
                    txtSearch.ForeColor = Color.Black;
                }
            };
            this.txtSearch.Leave += (s, e) => {
                if (string.IsNullOrWhiteSpace(txtSearch.Text))
                {
                    txtSearch.Text = "Kitob nomi, muallif yoki kategoriya...";
                    txtSearch.ForeColor = Color.Gray;
                }
            };
            this.Controls.Add(this.txtSearch);

            // Search Button
            this.btnSearchBooks.Text = "🔍 QIDIRISH";
            this.btnSearchBooks.Font = new Font("Arial", 10F, FontStyle.Bold);
            this.btnSearchBooks.Location = new Point(830, 78);
            this.btnSearchBooks.Size = new Size(140, 32);
            this.btnSearchBooks.BackColor = Color.FromArgb(0, 123, 255);
            this.btnSearchBooks.ForeColor = Color.White;
            this.btnSearchBooks.FlatStyle = FlatStyle.Flat;
            this.btnSearchBooks.FlatAppearance.BorderSize = 0;
            this.btnSearchBooks.Cursor = Cursors.Hand;
            this.btnSearchBooks.Click += BtnSearchBooks_Click;
            this.Controls.Add(this.btnSearchBooks);

            // DataGridView
            this.dgvBooks.Location = new Point(30, 130);
            this.dgvBooks.Size = new Size(940, 450);
            this.dgvBooks.BackgroundColor = Color.White;
            this.dgvBooks.BorderStyle = BorderStyle.Fixed3D;
            this.dgvBooks.AllowUserToAddRows = false;
            this.dgvBooks.AllowUserToDeleteRows = false;
            this.dgvBooks.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvBooks.MultiSelect = false;
            this.dgvBooks.ReadOnly = true;
            this.dgvBooks.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvBooks.RowHeadersWidth = 25;
            this.dgvBooks.Font = new Font("Arial", 10F);
            this.dgvBooks.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 10F, FontStyle.Bold);
            this.dgvBooks.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(255, 140, 0);
            this.dgvBooks.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            this.dgvBooks.EnableHeadersVisualStyles = false;

            // Ustunlar
            this.dgvBooks.Columns.Add("Title", "Kitob nomi");
            this.dgvBooks.Columns.Add("Author", "Muallif");
            this.dgvBooks.Columns.Add("Category", "Kategoriya");
            this.dgvBooks.Columns.Add("Year", "Yili");
            this.dgvBooks.Columns.Add("Status", "Holati");

            this.dgvBooks.Columns["Year"].Width = 60;
            this.dgvBooks.Columns["Status"].Width = 80;

            this.Controls.Add(this.dgvBooks);

            // Search Books Button (bu yerda tugma nomini o'zgartirish kerak, chunki yuqorida ham btnSearchBooks bor)
            Button btnFindBooks = new Button();
            btnFindBooks.Text = "📚 KITOBNI QIDIRISH";
            btnFindBooks.Font = new Font("Arial", 11F, FontStyle.Bold);
            btnFindBooks.Location = new Point(30, 610);
            btnFindBooks.Size = new Size(200, 50);
            btnFindBooks.BackColor = Color.FromArgb(0, 123, 255);
            btnFindBooks.ForeColor = Color.White;
            btnFindBooks.FlatStyle = FlatStyle.Flat;
            btnFindBooks.FlatAppearance.BorderSize = 0;
            btnFindBooks.Cursor = Cursors.Hand;
            btnFindBooks.Click += BtnSearchBooks_Click;
            this.Controls.Add(btnFindBooks);

            // My Borrows Button
            this.btnMyBorrows.Text = "📖 MENING KITOJLARIM";
            this.btnMyBorrows.Font = new Font("Arial", 11F, FontStyle.Bold);
            this.btnMyBorrows.Location = new Point(240, 610);
            this.btnMyBorrows.Size = new Size(220, 50);
            this.btnMyBorrows.BackColor = Color.FromArgb(40, 167, 69);
            this.btnMyBorrows.ForeColor = Color.White;
            this.btnMyBorrows.FlatStyle = FlatStyle.Flat;
            this.btnMyBorrows.FlatAppearance.BorderSize = 0;
            this.btnMyBorrows.Cursor = Cursors.Hand;
            this.btnMyBorrows.Click += BtnMyBorrows_Click;
            this.Controls.Add(this.btnMyBorrows);

            // Back Button
            this.btnBack.Text = "◀️ ORQAGA";
            this.btnBack.Font = new Font("Arial", 11F, FontStyle.Bold);
            this.btnBack.Location = new Point(770, 610);
            this.btnBack.Size = new Size(200, 50);
            this.btnBack.BackColor = Color.FromArgb(108, 117, 125);
            this.btnBack.ForeColor = Color.White;
            this.btnBack.FlatStyle = FlatStyle.Flat;
            this.btnBack.FlatAppearance.BorderSize = 0;
            this.btnBack.Cursor = Cursors.Hand;
            this.btnBack.Click += BtnBack_Click;
            this.Controls.Add(this.btnBack);

            ((System.ComponentModel.ISupportInitialize)(this.dgvBooks)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private void LoadData()
        {
            dgvBooks.Rows.Clear();
            dgvBooks.Rows.Add("C# dasturlash asoslari", "Alijon Valiyev", "Dasturlash", "2022", "📗 Mavjud");
            dgvBooks.Rows.Add("Maqsad", "S. Xovard", "Biznes", "2018", "📕 Ijarada");
            dgvBooks.Rows.Add("O'tkan kunlar", "Abdulla Qodiriy", "Adabiyot", "1926", "📗 Mavjud");
            dgvBooks.Rows.Add("Algoritmlar", "T. Kormen", "Informatika", "2009", "📗 Mavjud");
            dgvBooks.Rows.Add("Atom odatlar", "J. Klear", "Psixologiya", "2018", "📕 Ijarada");
            dgvBooks.Rows.Add("Fizika kursi", "P. G. Xrensov", "Fan", "2015", "📗 Mavjud");
            dgvBooks.Rows.Add("Ingliz tili grammatikasi", "R. Mərfi", "Tillar", "2020", "📗 Mavjud");
            dgvBooks.Rows.Add("Iqtisodiyot nazariyasi", "N. G. Mankiw", "Iqtisod", "2014", "📕 Ijarada");
        }

        private void BtnSearchBooks_Click(object sender, EventArgs e)
        {
            string searchText = txtSearch.Text;
            if (searchText == "Kitob nomi, muallif yoki kategoriya..." || string.IsNullOrWhiteSpace(searchText))
            {
                MessageBox.Show("Qidiruv uchun ma'lumot kiriting!",
                    "Ma'lumot", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string searchLower = searchText.ToLower();

            foreach (DataGridViewRow row in dgvBooks.Rows)
            {
                string title = row.Cells["Title"].Value?.ToString() ?? "";
                string author = row.Cells["Author"].Value?.ToString() ?? "";
                string category = row.Cells["Category"].Value?.ToString() ?? "";

                if (title.ToLower().Contains(searchLower) ||
                    author.ToLower().Contains(searchLower) ||
                    category.ToLower().Contains(searchLower))
                {
                    row.Selected = true;
                    dgvBooks.FirstDisplayedScrollingRowIndex = row.Index;
                    return;
                }
            }

            MessageBox.Show("Hech narsa topilmadi", "Natija",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnMyBorrows_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Mening ijara kitoblarim ro'yxati:\n\n" +
                "1. Maqsad (S. Xovard) - 15.12.2024 gacha\n" +
                "2. Atom odatlar (J. Klear) - 20.12.2024 gacha\n\n" +
                "⚠️ Eslatma: Kitoblarni vaqtida qaytaring!",
                "Mening Kitoblarim", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}