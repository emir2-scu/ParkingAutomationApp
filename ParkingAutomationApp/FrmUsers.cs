using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace ParkingAutomationApp
{
    public partial class FrmUsers : Form
    {
        SqlConnection con = new SqlConnection("Server=localhost\\SQLEXPRESS;Database=ParkingAutomationDB;Trusted_Connection=True;");

        TextBox txtUsername = new TextBox();
        TextBox txtPassword = new TextBox();

        Button btnAdd = new Button();
        Button btnDelete = new Button();
        Button btnRefresh = new Button();
        Button btnBack = new Button();

        DataGridView dgvUsers = new DataGridView();

        int selectedUserId = 0;

        public FrmUsers()
        {
            InitializeComponent();
            CreateUserScreen();
            LoadUsers();
        }

        private void CreateUserScreen()
        {
            this.Text = "Kullanıcı Yönetimi";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Size = new Size(800, 550);
            this.BackColor = Color.WhiteSmoke;

            Label title = new Label();
            title.Text = "KULLANICI YÖNETİMİ";
            title.Font = new Font("Arial", 16, FontStyle.Bold);
            title.Location = new Point(280, 25);
            title.Size = new Size(300, 35);
            this.Controls.Add(title);

            Label lblUsername = new Label();
            lblUsername.Text = "Kullanıcı Adı";
            lblUsername.Location = new Point(80, 90);
            lblUsername.Size = new Size(120, 25);
            this.Controls.Add(lblUsername);

            txtUsername.Location = new Point(210, 85);
            txtUsername.Size = new Size(200, 25);
            this.Controls.Add(txtUsername);

            Label lblPassword = new Label();
            lblPassword.Text = "Şifre";
            lblPassword.Location = new Point(80, 130);
            lblPassword.Size = new Size(120, 25);
            this.Controls.Add(lblPassword);

            txtPassword.Location = new Point(210, 125);
            txtPassword.Size = new Size(200, 25);
            this.Controls.Add(txtPassword);

            btnAdd.Text = "Kullanıcı Ekle";
            btnAdd.Location = new Point(450, 85);
            btnAdd.Size = new Size(130, 35);
            btnAdd.Click += btnAdd_Click;
            this.Controls.Add(btnAdd);

            btnDelete.Text = "Sil";
            btnDelete.Location = new Point(590, 85);
            btnDelete.Size = new Size(90, 35);
            btnDelete.Click += btnDelete_Click;
            this.Controls.Add(btnDelete);

            btnRefresh.Text = "Yenile";
            btnRefresh.Location = new Point(450, 130);
            btnRefresh.Size = new Size(110, 35);
            btnRefresh.Click += btnRefresh_Click;
            this.Controls.Add(btnRefresh);

            btnBack.Text = "Geri Dön";
            btnBack.Location = new Point(570, 130);
            btnBack.Size = new Size(110, 35);
            btnBack.Click += btnBack_Click;
            this.Controls.Add(btnBack);

            dgvUsers.Location = new Point(80, 200);
            dgvUsers.Size = new Size(600, 270);
            dgvUsers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvUsers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUsers.ReadOnly = true;
            dgvUsers.CellClick += dgvUsers_CellClick;
            this.Controls.Add(dgvUsers);
        }

        private void LoadUsers()
        {
            con.Open();

            SqlDataAdapter da = new SqlDataAdapter(
                "SELECT UserID AS 'Kullanıcı ID', Username AS 'Kullanıcı Adı', Password AS 'Şifre' FROM Users",
                con);

            DataTable dt = new DataTable();
            da.Fill(dt);
            dgvUsers.DataSource = dt;

            con.Close();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (txtUsername.Text == "" || txtPassword.Text == "")
            {
                MessageBox.Show("Kullanıcı adı ve şifre boş bırakılamaz.");
                return;
            }

            con.Open();

            SqlCommand checkCmd = new SqlCommand(
                "SELECT COUNT(*) FROM Users WHERE Username=@username", con);

            checkCmd.Parameters.AddWithValue("@username", txtUsername.Text);

            int existingUser = Convert.ToInt32(checkCmd.ExecuteScalar());

            if (existingUser > 0)
            {
                con.Close();
                MessageBox.Show("Bu kullanıcı adı zaten var.");
                return;
            }

            SqlCommand cmd = new SqlCommand(
                "INSERT INTO Users (Username, Password) VALUES (@username, @password)", con);

            cmd.Parameters.AddWithValue("@username", txtUsername.Text);
            cmd.Parameters.AddWithValue("@password", txtPassword.Text);

            cmd.ExecuteNonQuery();

            con.Close();

            MessageBox.Show("Kullanıcı başarıyla eklendi.");

            txtUsername.Clear();
            txtPassword.Clear();
            selectedUserId = 0;

            LoadUsers();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedUserId == 0)
            {
                MessageBox.Show("Lütfen silinecek kullanıcıyı tablodan seçiniz.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Seçilen kullanıcı silinsin mi?",
                "Silme Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.No)
                return;

            con.Open();

            SqlCommand cmd = new SqlCommand(
                "DELETE FROM Users WHERE UserID=@userId", con);

            cmd.Parameters.AddWithValue("@userId", selectedUserId);

            cmd.ExecuteNonQuery();

            con.Close();

            MessageBox.Show("Kullanıcı silindi.");

            selectedUserId = 0;
            txtUsername.Clear();
            txtPassword.Clear();

            LoadUsers();
        }

        private void dgvUsers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                selectedUserId = Convert.ToInt32(dgvUsers.Rows[e.RowIndex].Cells["Kullanıcı ID"].Value);
                txtUsername.Text = dgvUsers.Rows[e.RowIndex].Cells["Kullanıcı Adı"].Value.ToString();
                txtPassword.Text = dgvUsers.Rows[e.RowIndex].Cells["Şifre"].Value.ToString();
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            selectedUserId = 0;
            txtUsername.Clear();
            txtPassword.Clear();
            LoadUsers();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}