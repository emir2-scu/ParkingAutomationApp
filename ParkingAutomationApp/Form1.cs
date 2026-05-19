using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace ParkingAutomationApp
{
    public partial class Form1 : Form
    {
        SqlConnection con = new SqlConnection("Server=localhost\\SQLEXPRESS;Database=ParkingAutomationDB;Trusted_Connection=True;");

        TextBox txtUsername = new TextBox();
        TextBox txtPassword = new TextBox();

        Button btnLogin = new Button();
        Button btnClear = new Button();
        Button btnExit = new Button();

        public Form1()
        {
            InitializeComponent();
            CreateLoginScreen();
        }

        private void CreateLoginScreen()
        {
            this.Controls.Clear();

            this.Text = "Otopark Otomasyon Sistemi - Giriş";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Size = new Size(850, 520);
            this.BackColor = Color.FromArgb(245, 247, 250);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            Panel leftPanel = new Panel();
            leftPanel.Location = new Point(0, 0);
            leftPanel.Size = new Size(330, 520);
            leftPanel.BackColor = Color.FromArgb(25, 42, 86);
            this.Controls.Add(leftPanel);

            PictureBox logoBox = new PictureBox();
            logoBox.Location = new Point(55, 45);
            logoBox.Size = new Size(200, 120);
            logoBox.SizeMode = PictureBoxSizeMode.Zoom;
            logoBox.BackColor = Color.White;
            logoBox.BorderStyle = BorderStyle.None;

            string logoPath = @"C:\Users\emir9\source\repos\ParkingAutomationApp\ParkingAutomationApp\logo.png.png";

            if (System.IO.File.Exists(logoPath))
            {
                logoBox.Image = Image.FromFile(logoPath);
            }
            else
            {
                MessageBox.Show("Logo bulunamadı: " + logoPath);
            }

            leftPanel.Controls.Add(logoBox);
            if (System.IO.File.Exists(logoPath))
            {
                logoBox.Image = Image.FromFile(logoPath);
            }

            leftPanel.Controls.Add(logoBox);

            Label slogan = new Label();
            slogan.Text = "Otopark yönetimini hızlı,\ngüvenli ve dijital hale getirir.";
            slogan.Font = new Font("Arial", 11, FontStyle.Regular);
            slogan.ForeColor = Color.LightGray;
            slogan.Location = new Point(45, 185);
            slogan.Size = new Size(240, 70);
            leftPanel.Controls.Add(slogan);

            Label version = new Label();
            version.Text = "Otopark Otomasyon Sistemi";
            version.Font = new Font("Arial", 9, FontStyle.Regular);
            version.ForeColor = Color.LightGray;
            version.Location = new Point(45, 440);
            version.Size = new Size(220, 25);
            leftPanel.Controls.Add(version);

            Panel loginCard = new Panel();
            loginCard.Location = new Point(430, 75);
            loginCard.Size = new Size(320, 360);
            loginCard.BackColor = Color.White;
            loginCard.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(loginCard);

            Label title = new Label();
            title.Text = "Giriş Yap";
            title.Font = new Font("Arial", 22, FontStyle.Bold);
            title.ForeColor = Color.FromArgb(30, 50, 80);
            title.Location = new Point(35, 30);
            title.Size = new Size(220, 40);
            loginCard.Controls.Add(title);

            Label subtitle = new Label();
            subtitle.Text = "Sisteme erişmek için bilgilerinizi girin.";
            subtitle.Font = new Font("Arial", 9);
            subtitle.ForeColor = Color.Gray;
            subtitle.Location = new Point(38, 75);
            subtitle.Size = new Size(250, 25);
            loginCard.Controls.Add(subtitle);

            Label lblUsername = new Label();
            lblUsername.Text = "Kullanıcı Adı";
            lblUsername.Font = new Font("Arial", 10, FontStyle.Bold);
            lblUsername.ForeColor = Color.FromArgb(30, 50, 80);
            lblUsername.Location = new Point(38, 120);
            lblUsername.Size = new Size(200, 25);
            loginCard.Controls.Add(lblUsername);

            txtUsername.Location = new Point(40, 145);
            txtUsername.Size = new Size(240, 30);
            txtUsername.Font = new Font("Arial", 10);
            loginCard.Controls.Add(txtUsername);

            Label lblPassword = new Label();
            lblPassword.Text = "Şifre";
            lblPassword.Font = new Font("Arial", 10, FontStyle.Bold);
            lblPassword.ForeColor = Color.FromArgb(30, 50, 80);
            lblPassword.Location = new Point(38, 190);
            lblPassword.Size = new Size(200, 25);
            loginCard.Controls.Add(lblPassword);

            txtPassword.Location = new Point(40, 215);
            txtPassword.Size = new Size(240, 30);
            txtPassword.Font = new Font("Arial", 10);
            txtPassword.UseSystemPasswordChar = true;
            loginCard.Controls.Add(txtPassword);

            btnLogin.Text = "Giriş Yap";
            btnLogin.Location = new Point(40, 270);
            btnLogin.Size = new Size(240, 38);
            StyleButton(btnLogin, Color.FromArgb(52, 152, 219));
            btnLogin.Click += btnLogin_Click;
            loginCard.Controls.Add(btnLogin);

            btnClear.Text = "Temizle";
            btnClear.Location = new Point(40, 318);
            btnClear.Size = new Size(110, 34);
            StyleButton(btnClear, Color.FromArgb(46, 204, 113));
            btnClear.Click += btnClear_Click;
            loginCard.Controls.Add(btnClear);

            btnExit.Text = "Çıkış";
            btnExit.Location = new Point(170, 318);
            btnExit.Size = new Size(110, 34);
            StyleButton(btnExit, Color.FromArgb(231, 76, 60));
            btnExit.Click += btnExit_Click;
            loginCard.Controls.Add(btnExit);
            this.AcceptButton = btnLogin;
        }

        private void StyleButton(Button btn, Color color)
        {
            btn.BackColor = color;
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Font = new Font("Arial", 10, FontStyle.Bold);
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (txtUsername.Text == "" || txtPassword.Text == "")
            {
                MessageBox.Show("Kullanıcı adı ve şifre boş bırakılamaz.");
                return;
            }

            con.Open();

            SqlCommand cmd = new SqlCommand(
                "SELECT COUNT(*) FROM Users WHERE Username=@username AND Password=@password", con);

            cmd.Parameters.AddWithValue("@username", txtUsername.Text);
            cmd.Parameters.AddWithValue("@password", txtPassword.Text);

            int result = Convert.ToInt32(cmd.ExecuteScalar());

            con.Close();

            if (result > 0)
            {
                MessageBox.Show("Giriş başarılı.");

                FrmDashboard dashboard = new FrmDashboard();
                dashboard.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Kullanıcı adı veya şifre hatalı.");
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtUsername.Clear();
            txtPassword.Clear();
            txtUsername.Focus();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}