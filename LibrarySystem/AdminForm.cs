using System;
using System.Drawing;
using System.Windows.Forms;

namespace LibrarySystem
{
    public partial class AdminForm : Form
    {
        private DataGridView dgvBooks;
        private Button btnAddBook;
        private Button btnEditBook;
        private Button btnDeleteBook;
        private Button btnManageUsers;
        private Button btnBack;

        public AdminForm()
        {
            InitializeForm();
            LoadData();
        }

        private void InitializeForm()
        {
            this.dgvBooks = new DataGridView();
            this.btnAddBook = new Button();
            this.btnEditBook = new Button();
            this.btnDeleteBook = new Button();
            this.btnManageUsers = new Button();
            this.btnBack = new Button();

            ((System.ComponentModel.ISupportInitialize)(this.dgvBooks)).BeginInit();
            this.SuspendLayout();

            // Form
            this.Text = "Admin Paneli - Kitoblar Boshqaruvi";
            this.ClientSize = new Size(1000, 700);
            this.BackColor = Color.White;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            // Title
            Label lblTitle = new Label();
            lblTitle.Text = "📚 ADMIN PANELI";
            lblTitle.Font = new Font("Arial", 22F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(0, 51, 153);
            lblTitle.Location = new Point(370, 20);
            lblTitle.Size = new Size(280, 40);
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            this.Controls.Add(lblTitle);

            // DataGridView
            this.dgvBooks.Location = new Point(30, 80);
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
            this.dgvBooks.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(0, 51, 153);
            this.dgvBooks.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            this.dgvBooks.EnableHeadersVisualStyles = false;

            // Ustunlar
            this.dgvBooks.Columns.Add("ID", "ID");
            this.dgvBooks.Columns.Add("Title", "Kitob nomi");
            this.dgvBooks.Columns.Add("Author", "Muallif");
            this.dgvBooks.Columns.Add("ISBN", "ISBN");
            this.dgvBooks.Columns.Add("Category", "Kategoriya");
            this.dgvBooks.Columns.Add("Year", "Nashr yili");
            this.dgvBooks.Columns.Add("Status", "Holati");

            this.dgvBooks.Columns["ID"].Width = 50;
            this.dgvBooks.Columns["Year"].Width = 80;
            this.dgvBooks.Columns["Status"].Width = 100;

            this.Controls.Add(this.dgvBooks);

            // Add Button
            this.btnAddBook.Text = "➕ KITOB QO'SHISH";
            this.btnAddBook.Font = new Font("Arial", 11F, FontStyle.Bold);
            this.btnAddBook.Location = new Point(30, 560);
            this.btnAddBook.Size = new Size(180, 50);
            this.btnAddBook.BackColor = Color.FromArgb(40, 167, 69);
            this.btnAddBook.ForeColor = Color.White;
            this.btnAddBook.FlatStyle = FlatStyle.Flat;
            this.btnAddBook.FlatAppearance.BorderSize = 0;
            this.btnAddBook.Cursor = Cursors.Hand;
            this.btnAddBook.Click += BtnAddBook_Click;
            this.Controls.Add(this.btnAddBook);

            // Edit Button
            this.btnEditBook.Text = "✏️ TAHRIRLASH";
            this.btnEditBook.Font = new Font("Arial", 11F, FontStyle.Bold);
            this.btnEditBook.Location = new Point(220, 560);
            this.btnEditBook.Size = new Size(150, 50);
            this.btnEditBook.BackColor = Color.FromArgb(255, 193, 7);
            this.btnEditBook.ForeColor = Color.White;
            this.btnEditBook.FlatStyle = FlatStyle.Flat;
            this.btnEditBook.FlatAppearance.BorderSize = 0;
            this.btnEditBook.Cursor = Cursors.Hand;
            this.btnEditBook.Click += BtnEditBook_Click;
            this.Controls.Add(this.btnEditBook);

            // Delete Button
            this.btnDeleteBook.Text = "🗑️ O'CHIRISH";
            this.btnDeleteBook.Font = new Font("Arial", 11F, FontStyle.Bold);
            this.btnDeleteBook.Location = new Point(380, 560);
            this.btnDeleteBook.Size = new Size(150, 50);
            this.btnDeleteBook.BackColor = Color.FromArgb(220, 53, 69);
            this.btnDeleteBook.ForeColor = Color.White;
            this.btnDeleteBook.FlatStyle = FlatStyle.Flat;
            this.btnDeleteBook.FlatAppearance.BorderSize = 0;
            this.btnDeleteBook.Cursor = Cursors.Hand;
            this.btnDeleteBook.Click += BtnDeleteBook_Click;
            this.Controls.Add(this.btnDeleteBook);

            // Manage Users Button
            this.btnManageUsers.Text = "👥 FOYDALANUVCHILAR";
            this.btnManageUsers.Font = new Font("Arial", 11F, FontStyle.Bold);
            this.btnManageUsers.Location = new Point(540, 560);
            this.btnManageUsers.Size = new Size(200, 50);
            this.btnManageUsers.BackColor = Color.FromArgb(111, 66, 193);
            this.btnManageUsers.ForeColor = Color.White;
            this.btnManageUsers.FlatStyle = FlatStyle.Flat;
            this.btnManageUsers.FlatAppearance.BorderSize = 0;
            this.btnManageUsers.Cursor = Cursors.Hand;
            this.btnManageUsers.Click += BtnManageUsers_Click;
            this.Controls.Add(this.btnManageUsers);

            // Back Button
            this.btnBack.Text = "◀️ ORQAGA";
            this.btnBack.Font = new Font("Arial", 11F, FontStyle.Bold);
            this.btnBack.Location = new Point(820, 560);
            this.btnBack.Size = new Size(150, 50);
            this.btnBack.BackColor = Color.FromArgb(108, 117, 125);
            this.btnBack.ForeColor = Color.White;
            this.btnBack.FlatStyle = FlatStyle.Flat;
            this.btnBack.FlatAppearance.BorderSize = 0;
            this.btnBack.Cursor = Cursors.Hand;
            this.btnBack.Click += BtnBack_Click;
            this.Controls.Add(this.btnBack);

            ((System.ComponentModel.ISupportInitialize)(this.dgvBooks)).EndInit();
            this.ResumeLayout(false);
        }

        private void LoadData()
        {
            dgvBooks.Rows.Clear();
            dgvBooks.Rows.Add("1", "C# dasturlash asoslari", "Alijon Valiyev", "978-1-12345-678-9", "Dasturlash", "2022", "📗 Mavjud");
            dgvBooks.Rows.Add("2", "Maqsad", "S. Xovard", "978-1-23456-789-0", "Biznes", "2018", "📕 Ijarada");
            dgvBooks.Rows.Add("3", "O'tkan kunlar", "Abdulla Qodiriy", "978-1-34567-890-1", "Adabiyot", "1926", "📗 Mavjud");
            dgvBooks.Rows.Add("4", "Algoritmlar", "T. Kormen", "978-1-45678-901-2", "Informatika", "2009", "📗 Mavjud");
            dgvBooks.Rows.Add("5", "Atom odatlar", "J. Klear", "978-1-56789-012-3", "Psixologiya", "2018", "📕 Ijarada");
            dgvBooks.Rows.Add("6", "Fizika kursi", "P. G. Xrensov", "978-1-67890-123-4", "Fan", "2015", "📗 Mavjud");
            dgvBooks.Rows.Add("7", "Ingliz tili grammatikasi", "R. Mərfi", "978-1-78901-234-5", "Tillar", "2020", "📗 Mavjud");
            dgvBooks.Rows.Add("8", "Iqtisodiyot nazariyasi", "N. G. Mankiw", "978-1-89012-345-6", "Iqtisod", "2014", "📕 Ijarada");
        }

        private void BtnAddBook_Click(object sender, EventArgs e)
        {
            BookForm bookForm = new BookForm();
            if (bookForm.ShowDialog() == DialogResult.OK)
            {
                dgvBooks.Rows.Add(
                    (dgvBooks.Rows.Count + 1).ToString(),
                    bookForm.BookTitle,
                    bookForm.Author,
                    bookForm.ISBN,
                    bookForm.Category,
                    bookForm.Year,
                    "📗 Mavjud"
                );
                MessageBox.Show("✅ Kitob muvaffaqiyatli qo'shildi!", "Muvaffaqiyat",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnEditBook_Click(object sender, EventArgs e)
        {
            if (dgvBooks.SelectedRows.Count > 0)
            {
                DataGridViewRow selectedRow = dgvBooks.SelectedRows[0];
                BookForm bookForm = new BookForm(selectedRow);

                if (bookForm.ShowDialog() == DialogResult.OK)
                {
                    selectedRow.Cells["Title"].Value = bookForm.BookTitle;
                    selectedRow.Cells["Author"].Value = bookForm.Author;
                    selectedRow.Cells["ISBN"].Value = bookForm.ISBN;
                    selectedRow.Cells["Category"].Value = bookForm.Category;
                    selectedRow.Cells["Year"].Value = bookForm.Year;

                    MessageBox.Show("✅ Kitob muvaffaqiyatli yangilandi!", "Muvaffaqiyat",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else
            {
                MessageBox.Show("Iltimos, kitobni tanlang!", "Ogohlantirish",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnDeleteBook_Click(object sender, EventArgs e)
        {
            if (dgvBooks.SelectedRows.Count > 0)
            {
                string bookTitle = dgvBooks.SelectedRows[0].Cells["Title"].Value.ToString();

                DialogResult result = MessageBox.Show(
                    $"\"{bookTitle}\" kitobini o'chirmoqchimisiz?",
                    "Tasdiqlash",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    dgvBooks.Rows.RemoveAt(dgvBooks.SelectedRows[0].Index);
                    MessageBox.Show("Kitob muvaffaqiyatli o'chirildi!", "Muvaffaqiyat",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else
            {
                MessageBox.Show("Iltimos, kitobni tanlang!", "Ogohlantirish",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnManageUsers_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Foydalanuvchilarni boshqarish paneli\n\nKeyingi versiyada qo'shiladi.",
                "Ma'lumot", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}