using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace ParkingAutomationApp
{
    public partial class FrmVehicleList : Form
    {
        SqlConnection con = new SqlConnection("Server=localhost\\SQLEXPRESS;Database=ParkingAutomationDB;Trusted_Connection=True;");

        DataGridView dgvVehicles = new DataGridView();

        TextBox txtSearch = new TextBox();

        Button btnSearch = new Button();
        Button btnRefresh = new Button();
        Button btnBack = new Button();

        public FrmVehicleList()
        {
            InitializeComponent();
            CreateVehicleListScreen();
            LoadVehicles();
        }

        private void CreateVehicleListScreen()
        {
            this.Text = "Araç Listesi";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Size = new Size(1200, 700);
            this.BackColor = Color.FromArgb(245, 247, 250);

            Label title = new Label();
            title.Text = "ARAÇ LİSTESİ";
            title.Font = new Font("Arial", 22, FontStyle.Bold);
            title.ForeColor = Color.FromArgb(30, 50, 80);
            title.Location = new Point(40, 30);
            title.Size = new Size(350, 45);
            this.Controls.Add(title);

            Label subtitle = new Label();
            subtitle.Text = "Otoparktaki tüm araç kayıtlarını görüntüleyin.";
            subtitle.Font = new Font("Arial", 10, FontStyle.Regular);
            subtitle.ForeColor = Color.Gray;
            subtitle.Location = new Point(45, 75);
            subtitle.Size = new Size(450, 25);
            this.Controls.Add(subtitle);

            Panel searchPanel = new Panel();
            searchPanel.Location = new Point(40, 120);
            searchPanel.Size = new Size(1100, 70);
            searchPanel.BackColor = Color.White;
            searchPanel.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(searchPanel);

            Label lblSearch = new Label();
            lblSearch.Text = "Plaka Ara";
            lblSearch.Font = new Font("Arial", 10, FontStyle.Bold);
            lblSearch.Location = new Point(20, 23);
            lblSearch.Size = new Size(100, 25);
            searchPanel.Controls.Add(lblSearch);

            txtSearch.Location = new Point(120, 20);
            txtSearch.Size = new Size(220, 30);
            txtSearch.Font = new Font("Arial", 10);
            searchPanel.Controls.Add(txtSearch);

            btnSearch.Text = "Ara";
            btnSearch.Location = new Point(370, 18);
            btnSearch.Size = new Size(100, 35);
            btnSearch.BackColor = Color.FromArgb(52, 152, 219);
            btnSearch.ForeColor = Color.White;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.Click += btnSearch_Click;
            searchPanel.Controls.Add(btnSearch);

            btnRefresh.Text = "Yenile";
            btnRefresh.Location = new Point(490, 18);
            btnRefresh.Size = new Size(100, 35);
            btnRefresh.BackColor = Color.FromArgb(46, 204, 113);
            btnRefresh.ForeColor = Color.White;
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.Click += btnRefresh_Click;
            searchPanel.Controls.Add(btnRefresh);

            btnBack.Text = "Geri Dön";
            btnBack.Location = new Point(610, 18);
            btnBack.Size = new Size(120, 35);
            btnBack.BackColor = Color.FromArgb(231, 76, 60);
            btnBack.ForeColor = Color.White;
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.FlatAppearance.BorderSize = 0;
            btnBack.Click += btnBack_Click;
            searchPanel.Controls.Add(btnBack);

            dgvVehicles.Location = new Point(40, 220);
            dgvVehicles.Size = new Size(1100, 380);

            dgvVehicles.BackgroundColor = Color.White;
            dgvVehicles.BorderStyle = BorderStyle.None;

            dgvVehicles.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgvVehicles.EnableHeadersVisualStyles = false;

            dgvVehicles.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(25, 42, 86);
            dgvVehicles.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvVehicles.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 10, FontStyle.Bold);

            dgvVehicles.ColumnHeadersHeight = 40;

            dgvVehicles.DefaultCellStyle.Font = new Font("Arial", 10);
            dgvVehicles.DefaultCellStyle.SelectionBackColor = Color.FromArgb(52, 152, 219);
            dgvVehicles.DefaultCellStyle.SelectionForeColor = Color.White;

            dgvVehicles.RowTemplate.Height = 35;

            dgvVehicles.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvVehicles.ReadOnly = true;

            this.Controls.Add(dgvVehicles);
        }

        private void LoadVehicles()
        {
            con.Open();

            SqlDataAdapter da = new SqlDataAdapter(
                @"SELECT 
                    v.VehicleID AS 'Araç ID',
                    v.Plate AS 'Plaka',
                    v.Brand AS 'Marka / Model',
                    v.Color AS 'Renk',
                    v.VehicleType AS 'Araç Türü',
                    ps.SpotNumber AS 'Park Yeri',
                    pt.EntryTime AS 'Giriş Saati',
                    pt.ExitTime AS 'Çıkış Saati',
                    pt.Fee AS 'Ücret',
                    pt.IsPaid AS 'Ödendi Mi'
                  FROM Vehicles v
                  INNER JOIN ParkingTransactions pt ON v.VehicleID = pt.VehicleID
                  INNER JOIN ParkingSpots ps ON pt.SpotID = ps.SpotID
                  ORDER BY pt.EntryTime DESC", con);

            DataTable dt = new DataTable();

            da.Fill(dt);

            dgvVehicles.DataSource = dt;

            con.Close();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            con.Open();

            SqlDataAdapter da = new SqlDataAdapter(
                @"SELECT 
                    v.VehicleID AS 'Araç ID',
                    v.Plate AS 'Plaka',
                    v.Brand AS 'Marka / Model',
                    v.Color AS 'Renk',
                    v.VehicleType AS 'Araç Türü',
                    ps.SpotNumber AS 'Park Yeri',
                    pt.EntryTime AS 'Giriş Saati',
                    pt.ExitTime AS 'Çıkış Saati',
                    pt.Fee AS 'Ücret',
                    pt.IsPaid AS 'Ödendi Mi'
                  FROM Vehicles v
                  INNER JOIN ParkingTransactions pt ON v.VehicleID = pt.VehicleID
                  INNER JOIN ParkingSpots ps ON pt.SpotID = ps.SpotID
                  WHERE v.Plate LIKE @plate
                  ORDER BY pt.EntryTime DESC", con);

            da.SelectCommand.Parameters.AddWithValue("@plate", "%" + txtSearch.Text + "%");

            DataTable dt = new DataTable();

            da.Fill(dt);

            dgvVehicles.DataSource = dt;

            con.Close();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            LoadVehicles();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}