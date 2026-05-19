using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace ParkingAutomationApp
{
    public partial class FrmSubscribers : Form
    {
        SqlConnection con = new SqlConnection("Server=localhost\\SQLEXPRESS;Database=ParkingAutomationDB;Trusted_Connection=True;");

        TextBox txtPlate = new TextBox();
        TextBox txtBrand = new TextBox();
        TextBox txtColor = new TextBox();
        TextBox txtVehicleType = new TextBox();

        DateTimePicker dtStart = new DateTimePicker();
        DateTimePicker dtEnd = new DateTimePicker();

        Button btnAdd = new Button();
        Button btnRefresh = new Button();
        Button btnBack = new Button();

        DataGridView dgvSubscribers = new DataGridView();

        public FrmSubscribers()
        {
            InitializeComponent();
            CreateSubscriberScreen();
            LoadSubscribers();
        }

        private void CreateSubscriberScreen()
        {
            this.Text = "Abone İşlemleri";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Size = new Size(1000, 650);
            this.BackColor = Color.WhiteSmoke;

            Label title = new Label();
            title.Text = "ABONE İŞLEMLERİ";
            title.Font = new Font("Arial", 16, FontStyle.Bold);
            title.Location = new Point(390, 25);
            title.Size = new Size(300, 35);
            this.Controls.Add(title);

            AddLabel("Plaka", 70, 90);
            AddTextBox(txtPlate, 190, 85);

            AddLabel("Marka / Model", 70, 130);
            AddTextBox(txtBrand, 190, 125);

            AddLabel("Renk", 70, 170);
            AddTextBox(txtColor, 190, 165);

            AddLabel("Araç Türü", 70, 210);
            AddTextBox(txtVehicleType, 190, 205);

            AddLabel("Başlangıç", 450, 90);
            dtStart.Location = new Point(570, 85);
            dtStart.Size = new Size(200, 25);
            this.Controls.Add(dtStart);

            AddLabel("Bitiş", 450, 130);
            dtEnd.Location = new Point(570, 125);
            dtEnd.Size = new Size(200, 25);
            dtEnd.Value = DateTime.Now.AddMonths(1);
            this.Controls.Add(dtEnd);

            btnAdd.Text = "Abone Ekle";
            btnAdd.Location = new Point(570, 180);
            btnAdd.Size = new Size(140, 35);
            btnAdd.Click += btnAdd_Click;
            this.Controls.Add(btnAdd);

            btnRefresh.Text = "Yenile";
            btnRefresh.Location = new Point(720, 180);
            btnRefresh.Size = new Size(100, 35);
            btnRefresh.Click += btnRefresh_Click;
            this.Controls.Add(btnRefresh);

            btnBack.Text = "Geri Dön";
            btnBack.Location = new Point(830, 180);
            btnBack.Size = new Size(100, 35);
            btnBack.Click += btnBack_Click;
            this.Controls.Add(btnBack);

            dgvSubscribers.Location = new Point(70, 260);
            dgvSubscribers.Size = new Size(860, 300);
            dgvSubscribers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSubscribers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSubscribers.ReadOnly = true;
            this.Controls.Add(dgvSubscribers);
        }

        private void AddLabel(string text, int x, int y)
        {
            Label lbl = new Label();
            lbl.Text = text;
            lbl.Location = new Point(x, y);
            lbl.Size = new Size(110, 25);
            this.Controls.Add(lbl);
        }

        private void AddTextBox(TextBox txt, int x, int y)
        {
            txt.Location = new Point(x, y);
            txt.Size = new Size(200, 25);
            this.Controls.Add(txt);
        }

        private void LoadSubscribers()
        {
            con.Open();

            SqlDataAdapter da = new SqlDataAdapter(
                @"SELECT 
                    s.SubscriberID AS 'Abone ID',
                    v.Plate AS 'Plaka',
                    v.Brand AS 'Marka / Model',
                    v.Color AS 'Renk',
                    v.VehicleType AS 'Araç Türü',
                    s.StartDate AS 'Başlangıç Tarihi',
                    s.EndDate AS 'Bitiş Tarihi'
                  FROM Subscribers s
                  INNER JOIN Vehicles v ON s.VehicleID = v.VehicleID
                  ORDER BY s.EndDate DESC", con);

            DataTable dt = new DataTable();
            da.Fill(dt);
            dgvSubscribers.DataSource = dt;

            con.Close();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (txtPlate.Text == "")
            {
                MessageBox.Show("Plaka boş bırakılamaz.");
                return;
            }

            string plate = txtPlate.Text.ToUpper();

            con.Open();

            SqlCommand checkCmd = new SqlCommand(
                @"SELECT COUNT(*) 
                  FROM Subscribers s
                  INNER JOIN Vehicles v ON s.VehicleID = v.VehicleID
                  WHERE v.Plate=@plate AND s.EndDate >= CAST(GETDATE() AS DATE)", con);

            checkCmd.Parameters.AddWithValue("@plate", plate);

            int activeSubscriber = Convert.ToInt32(checkCmd.ExecuteScalar());

            if (activeSubscriber > 0)
            {
                con.Close();
                MessageBox.Show("Bu plakaya ait aktif abonelik zaten var.");
                return;
            }

            SqlCommand vehicleCmd = new SqlCommand(
                "INSERT INTO Vehicles (Plate, Brand, Color, VehicleType) OUTPUT INSERTED.VehicleID VALUES (@plate, @brand, @color, @type)",
                con);

            vehicleCmd.Parameters.AddWithValue("@plate", plate);
            vehicleCmd.Parameters.AddWithValue("@brand", txtBrand.Text);
            vehicleCmd.Parameters.AddWithValue("@color", txtColor.Text);
            vehicleCmd.Parameters.AddWithValue("@type", txtVehicleType.Text);

            int vehicleId = (int)vehicleCmd.ExecuteScalar();

            SqlCommand subCmd = new SqlCommand(
                "INSERT INTO Subscribers (VehicleID, StartDate, EndDate) VALUES (@vehicleId, @startDate, @endDate)",
                con);

            subCmd.Parameters.AddWithValue("@vehicleId", vehicleId);
            subCmd.Parameters.AddWithValue("@startDate", dtStart.Value.Date);
            subCmd.Parameters.AddWithValue("@endDate", dtEnd.Value.Date);

            subCmd.ExecuteNonQuery();

            con.Close();

            MessageBox.Show("Abone başarıyla eklendi.");
            ClearInputs();
            LoadSubscribers();
        }

        private void ClearInputs()
        {
            txtPlate.Clear();
            txtBrand.Clear();
            txtColor.Clear();
            txtVehicleType.Clear();
            dtStart.Value = DateTime.Now;
            dtEnd.Value = DateTime.Now.AddMonths(1);
            txtPlate.Focus();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadSubscribers();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}