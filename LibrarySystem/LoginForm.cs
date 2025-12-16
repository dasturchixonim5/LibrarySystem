using System;
using System.Drawing;
using System.Windows.Forms;

namespace LibrarySystem
{
    public class LoginForm : Form
    {
        private TextBox txtUser;
        private TextBox txtPass;
        private Button btnLogin;
        private Button btnExit;
        private ComboBox cmbRole;

        public LoginForm()
        {
            InitializeForm();
            SetupData();
        }

        private void InitializeForm()
        {
            this.txtUser = new TextBox();
            this.txtPass = new TextBox();
            this.btnLogin = new Button();
            this.btnExit = new Button();
            this.cmbRole = new ComboBox();

            this.SuspendLayout();

            // Form
            this.Text = "Kutubxona Tizimi - Kirish";
            this.ClientSize = new Size(450, 400);
            this.BackColor = Color.FromArgb(240, 248, 255);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            // Title
            Label lblTitle = new Label();
            lblTitle.Text = "📚 KUTUBXONA TIZIMI";
            lblTitle.Font = new Font("Arial", 20F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(25, 118, 210);
            lblTitle.Location = new Point(80, 40);
            lblTitle.Size = new Size(290, 40);
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            this.Controls.Add(lblTitle);

            // Subtitle
            Label lblSubtitle = new Label();
            lblSubtitle.Text = "Tizimga kirish";
            lblSubtitle.Font = new Font("Arial", 11F);
            lblSubtitle.ForeColor = Color.Gray;
            lblSubtitle.Location = new Point(150, 85);
            lblSubtitle.Size = new Size(150, 25);
            lblSubtitle.TextAlign = ContentAlignment.MiddleCenter;
            this.Controls.Add(lblSubtitle);

            // User Label
            Label lblUser = new Label();
            lblUser.Text = "Foydalanuvchi:";
            lblUser.Font = new Font("Arial", 10F);
            lblUser.Location = new Point(60, 140);
            lblUser.Size = new Size(120, 25);
            lblUser.TextAlign = ContentAlignment.MiddleLeft;
            this.Controls.Add(lblUser);

            // User TextBox
            this.txtUser.Font = new Font("Arial", 11F);
            this.txtUser.Location = new Point(190, 138);
            this.txtUser.Size = new Size(200, 30);
            this.txtUser.TabIndex = 0;
            this.Controls.Add(this.txtUser);

            // Password Label
            Label lblPass = new Label();
            lblPass.Text = "Parol:";
            lblPass.Font = new Font("Arial", 10F);
            lblPass.Location = new Point(60, 185);
            lblPass.Size = new Size(120, 25);
            lblPass.TextAlign = ContentAlignment.MiddleLeft;
            this.Controls.Add(lblPass);

            // Password TextBox
            this.txtPass.Font = new Font("Arial", 11F);
            this.txtPass.Location = new Point(190, 183);
            this.txtPass.Size = new Size(200, 30);
            this.txtPass.PasswordChar = '●';
            this.txtPass.TabIndex = 1;
            this.txtPass.KeyPress += TxtPass_KeyPress;
            this.Controls.Add(this.txtPass);

            // Role Label
            Label lblRole = new Label();
            lblRole.Text = "Rol:";
            lblRole.Font = new Font("Arial", 10F);
            lblRole.Location = new Point(60, 230);
            lblRole.Size = new Size(120, 25);
            lblRole.TextAlign = ContentAlignment.MiddleLeft;
            this.Controls.Add(lblRole);

            // Role ComboBox
            this.cmbRole.Font = new Font("Arial", 11F);
            this.cmbRole.Location = new Point(190, 228);
            this.cmbRole.Size = new Size(200, 30);
            this.cmbRole.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbRole.Items.AddRange(new object[] { "Admin", "Kutubxonachi", "Talaba" });
            this.cmbRole.TabIndex = 2;
            this.Controls.Add(this.cmbRole);

            // Login Button
            this.btnLogin.Text = "KIRISH";
            this.btnLogin.Font = new Font("Arial", 12F, FontStyle.Bold);
            this.btnLogin.Location = new Point(110, 300);
            this.btnLogin.Size = new Size(120, 50);
            this.btnLogin.BackColor = Color.FromArgb(76, 175, 80);
            this.btnLogin.ForeColor = Color.White;
            this.btnLogin.FlatStyle = FlatStyle.Flat;
            this.btnLogin.FlatAppearance.BorderSize = 0;
            this.btnLogin.Cursor = Cursors.Hand;
            this.btnLogin.TabIndex = 3;
            this.btnLogin.Click += BtnLogin_Click;
            this.Controls.Add(this.btnLogin);

            // Exit Button
            this.btnExit.Text = "CHIQISH";
            this.btnExit.Font = new Font("Arial", 12F, FontStyle.Bold);
            this.btnExit.Location = new Point(240, 300);
            this.btnExit.Size = new Size(120, 50);
            this.btnExit.BackColor = Color.FromArgb(244, 67, 54);
            this.btnExit.ForeColor = Color.White;
            this.btnExit.FlatStyle = FlatStyle.Flat;
            this.btnExit.FlatAppearance.BorderSize = 0;
            this.btnExit.Cursor = Cursors.Hand;
            this.btnExit.TabIndex = 4;
            this.btnExit.Click += BtnExit_Click;
            this.Controls.Add(this.btnExit);

            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private void SetupData()
        {
            txtUser.Text = "admin";
            txtPass.Text = "123";
            cmbRole.SelectedIndex = 0;
            txtUser.SelectAll();
            txtUser.Focus();
        }

        private void TxtPass_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                BtnLogin_Click(sender, e);
            }
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            string user = txtUser.Text.Trim();
            string pass = txtPass.Text;
            string role = cmbRole.Text;

            if (string.IsNullOrEmpty(user))
            {
                MessageBox.Show("❌ Foydalanuvchi nomini kiriting!", "Xato",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUser.Focus();
                return;
            }

            if (string.IsNullOrEmpty(pass))
            {
                MessageBox.Show("❌ Parolni kiriting!", "Xato",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPass.Focus();
                return;
            }

            if (string.IsNullOrEmpty(role))
            {
                MessageBox.Show("❌ Rolni tanlang!", "Xato",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbRole.Focus();
                return;
            }

            if (user == "admin" && pass == "123" && role == "Admin")
            {
                MessageBox.Show("✅ Muvaffaqiyatli!\n\nAdmin paneli ochilmoqda...",
                    "Xush kelibsiz!", MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.Hide();
                AdminForm adminForm = new AdminForm();
                adminForm.ShowDialog();
                this.Show();
                txtPass.Clear();
                txtUser.Focus();
            }
            else if (user == "kutubxona" && pass == "123" && role == "Kutubxonachi")
            {
                MessageBox.Show("✅ Muvaffaqiyatli!\n\nKutubxonachi paneli ochilmoqda...",
                    "Xush kelibsiz!", MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.Hide();
                LibrarianForm libForm = new LibrarianForm();
                libForm.ShowDialog();
                this.Show();
                txtPass.Clear();
                txtUser.Focus();
            }
            else if (user == "talaba" && pass == "123" && role == "Talaba")
            {
                MessageBox.Show("✅ Muvaffaqiyatli!\n\nTalaba paneli ochilmoqda...",
                    "Xush kelibsiz!", MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.Hide();
                StudentForm studentForm = new StudentForm();
                studentForm.ShowDialog();
                this.Show();
                txtPass.Clear();
                txtUser.Focus();
            }
            else
            {
                MessageBox.Show(
                    "❌ Xato login yoki parol!\n\n" +
                    "📝 Test ma'lumotlar:\n" +
                    "• admin / 123 / Admin\n" +
                    "• kutubxona / 123 / Kutubxonachi\n" +
                    "• talaba / 123 / Talaba",
                    "Xato", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPass.Clear();
                txtPass.Focus();
            }
        }

        private void BtnExit_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Dasturdan chiqmoqchimisiz?",
                "Chiqish",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}