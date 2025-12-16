using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace LibrarySystem
{
    public class LibrarianForm : Form
    {
        private DataGridView dgvBooks;
        private Button btnBorrow;
        private Button btnReturn;
        private Button btnSearch;
        private Button btnBack;
        private TextBox txtSearch;

        public LibrarianForm()
        {
            InitializeForm();
            LoadData();
        }

        private void InitializeForm()
        {
            this.dgvBooks = new DataGridView();
            this.btnBorrow = new Button();
            this.btnReturn = new Button();
            this.btnSearch = new Button();
            this.btnBack = new Button();
            this.txtSearch = new TextBox();

            ((System.ComponentModel.ISupportInitialize)(this.dgvBooks)).BeginInit();
            this.SuspendLayout();

            // Form
            this.Text = "Kutubxonachi Paneli";
            this.ClientSize = new Size(1000, 700);
            this.BackColor = Color.White;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            // Title
            Label lblTitle = new Label();
            lblTitle.Text = "📚 KUTUBXONACHI PANELI";
            lblTitle.Font = new Font("Arial", 22F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(34, 139, 34);
            lblTitle.Location = new Point(320, 20);
            lblTitle.Size = new Size(350, 40);
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            this.Controls.Add(lblTitle);

            // Search
            Label lblSearch = new Label();
            lblSearch.Text = "🔍 Qidirish:";
            lblSearch.Font = new Font("Arial", 11F, FontStyle.Bold);
            lblSearch.Location = new Point(30, 80);
            lblSearch.Size = new Size(90, 25);
            this.Controls.Add(lblSearch);

            // Search TextBox
            this.txtSearch.Font = new Font("Arial", 11F);
            this.txtSearch.Location = new Point(120, 78);
            this.txtSearch.Size = new Size(700, 30);
            this.txtSearch.ForeColor = Color.Gray;
            this.txtSearch.Text = "Kitob nomi, muallif yoki ISBN...";
            this.txtSearch.Enter += (s, e) => {
                if (txtSearch.Text == "Kitob nomi, muallif yoki ISBN...")
                {
                    txtSearch.Text = "";
                    txtSearch.ForeColor = Color.Black;
                }
            };
            this.txtSearch.Leave += (s, e) => {
                if (string.IsNullOrWhiteSpace(txtSearch.Text))
                {
                    txtSearch.Text = "Kitob nomi, muallif yoki ISBN...";
                    txtSearch.ForeColor = Color.Gray;
                }
            };
            this.Controls.Add(this.txtSearch);

            // Search Button
            this.btnSearch.Text = "🔍 QIDIRISH";
            this.btnSearch.Font = new Font("Arial", 10F, FontStyle.Bold);
            this.btnSearch.Location = new Point(830, 78);
            this.btnSearch.Size = new Size(140, 32);
            this.btnSearch.BackColor = Color.FromArgb(0, 123, 255);
            this.btnSearch.ForeColor = Color.White;
            this.btnSearch.FlatStyle = FlatStyle.Flat;
            this.btnSearch.FlatAppearance.BorderSize = 0;
            this.btnSearch.Cursor = Cursors.Hand;
            this.btnSearch.Click += BtnSearch_Click;
            this.Controls.Add(this.btnSearch);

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
            this.dgvBooks.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(34, 139, 34);
            this.dgvBooks.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            this.dgvBooks.EnableHeadersVisualStyles = false;

            // Ustunlar
            this.dgvBooks.Columns.Add("ID", "ID");
            this.dgvBooks.Columns.Add("Title", "Kitob nomi");
            this.dgvBooks.Columns.Add("Author", "Muallif");
            this.dgvBooks.Columns.Add("ISBN", "ISBN");
            this.dgvBooks.Columns.Add("Status", "Holati");
            this.dgvBooks.Columns.Add("DueDate", "Qaytarish muddati");

            this.dgvBooks.Columns["ID"].Width = 50;
            this.dgvBooks.Columns["Status"].Width = 100;
            this.dgvBooks.Columns["DueDate"].Width = 120;

            this.Controls.Add(this.dgvBooks);

            // Borrow Button
            this.btnBorrow.Text = "📖 IJARA BERISH";
            this.btnBorrow.Font = new Font("Arial", 11F, FontStyle.Bold);
            this.btnBorrow.Location = new Point(30, 610);
            this.btnBorrow.Size = new Size(200, 50);
            this.btnBorrow.BackColor = Color.FromArgb(40, 167, 69);
            this.btnBorrow.ForeColor = Color.White;
            this.btnBorrow.FlatStyle = FlatStyle.Flat;
            this.btnBorrow.FlatAppearance.BorderSize = 0;
            this.btnBorrow.Cursor = Cursors.Hand;
            this.btnBorrow.Click += BtnBorrow_Click;
            this.Controls.Add(this.btnBorrow);

            // Return Button
            this.btnReturn.Text = "↩️ QAYTARISH";
            this.btnReturn.Font = new Font("Arial", 11F, FontStyle.Bold);
            this.btnReturn.Location = new Point(240, 610);
            this.btnReturn.Size = new Size(200, 50);
            this.btnReturn.BackColor = Color.FromArgb(255, 193, 7);
            this.btnReturn.ForeColor = Color.White;
            this.btnReturn.FlatStyle = FlatStyle.Flat;
            this.btnReturn.FlatAppearance.BorderSize = 0;
            this.btnReturn.Cursor = Cursors.Hand;
            this.btnReturn.Click += BtnReturn_Click;
            this.Controls.Add(this.btnReturn);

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
            dgvBooks.Rows.Add("1", "C# dasturlash asoslari", "Alijon Valiyev", "978-1-12345-678-9", "📗 Mavjud", "");
            dgvBooks.Rows.Add("2", "Maqsad", "S. Xovard", "978-1-23456-789-0", "📕 Ijarada", "15.12.2024");
            dgvBooks.Rows.Add("3", "O'tkan kunlar", "Abdulla Qodiriy", "978-1-34567-890-1", "📗 Mavjud", "");
            dgvBooks.Rows.Add("4", "Algoritmlar", "T. Kormen", "978-1-45678-901-2", "📗 Mavjud", "");
            dgvBooks.Rows.Add("5", "Atom odatlar", "J. Klear", "978-1-56789-012-3", "📕 Ijarada", "20.12.2024");
            dgvBooks.Rows.Add("6", "Fizika kursi", "P. G. Xrensov", "978-1-67890-123-4", "📗 Mavjud", "");
            dgvBooks.Rows.Add("7", "Ingliz tili grammatikasi", "R. Mərfi", "978-1-78901-234-5", "📗 Mavjud", "");
            dgvBooks.Rows.Add("8", "Iqtisodiyot nazariyasi", "N. G. Mankiw", "978-1-89012-345-6", "📕 Ijarada", "18.12.2024");
        }

        private void BtnSearch_Click(object sender, EventArgs e)
        {
            string searchText = txtSearch.Text;
            if (searchText == "Kitob nomi, muallif yoki ISBN..." || string.IsNullOrWhiteSpace(searchText))
            {
                MessageBox.Show("Qidiruv uchun ma'lumot kiriting!",
                    "Ma'lumot", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Soddalashtirilgan qidiruv
            string searchLower = searchText.ToLower();

            foreach (DataGridViewRow row in dgvBooks.Rows)
            {
                string title = row.Cells["Title"].Value?.ToString() ?? "";
                string author = row.Cells["Author"].Value?.ToString() ?? "";
                string isbn = row.Cells["ISBN"].Value?.ToString() ?? "";

                if (title.ToLower().Contains(searchLower) ||
                    author.ToLower().Contains(searchLower) ||
                    isbn.ToLower().Contains(searchLower))
                {
                    row.Selected = true;
                    dgvBooks.FirstDisplayedScrollingRowIndex = row.Index;
                    MessageBox.Show($"Topildi: {title}", "Natija",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
            }

            MessageBox.Show("Hech narsa topilmadi", "Natija",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnBorrow_Click(object sender, EventArgs e)
        {
            if (dgvBooks.SelectedRows.Count > 0)
            {
                DataGridViewRow selectedRow = dgvBooks.SelectedRows[0];
                string status = selectedRow.Cells["Status"].Value?.ToString() ?? "";
                string bookTitle = selectedRow.Cells["Title"].Value?.ToString() ?? "";

                if (status == "📗 Mavjud")
                {
                    BorrowForm borrowForm = new BorrowForm(bookTitle);
                    if (borrowForm.ShowDialog() == DialogResult.OK)
                    {
                        selectedRow.Cells["Status"].Value = "📕 Ijarada";
                        selectedRow.Cells["DueDate"].Value = DateTime.Now.AddDays(14).ToString("dd.MM.yyyy");

                        MessageBox.Show($"✅ Kitob ijara berildi!\n\nKitob: {bookTitle}\n" +
                            $"Talaba: {borrowForm.StudentName}\n" +
                            $"ID raqam: {borrowForm.StudentID}\n" +
                            $"Qaytarish muddati: {DateTime.Now.AddDays(14):dd.MM.yyyy}",
                            "Muvaffaqiyat", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                else
                {
                    MessageBox.Show("⚠️ Bu kitob hozir mavjud emas!", "Ogohlantirish",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            else
            {
                MessageBox.Show("Iltimos, kitobni tanlang!", "Ogohlantirish",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnReturn_Click(object sender, EventArgs e)
        {
            if (dgvBooks.SelectedRows.Count > 0)
            {
                DataGridViewRow selectedRow = dgvBooks.SelectedRows[0];
                string status = selectedRow.Cells["Status"].Value?.ToString() ?? "";
                string bookTitle = selectedRow.Cells["Title"].Value?.ToString() ?? "";

                if (status == "📕 Ijarada")
                {
                    DialogResult result = MessageBox.Show(
                        $"\"{bookTitle}\" kitobini qaytarmoqchimisiz?",
                        "Tasdiqlash",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    if (result == DialogResult.Yes)
                    {
                        selectedRow.Cells["Status"].Value = "📗 Mavjud";
                        selectedRow.Cells["DueDate"].Value = "";

                        MessageBox.Show($"✅ Kitob muvaffaqiyatli qaytarildi!",
                            "Muvaffaqiyat", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                else
                {
                    MessageBox.Show("⚠️ Bu kitob kutubxonada mavjud!", "Ogohlantirish",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else
            {
                MessageBox.Show("Iltimos, kitobni tanlang!", "Ogohlantirish",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}