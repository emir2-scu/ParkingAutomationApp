using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace ParkingAutomationApp
{
    public partial class FrmVehicleEntry : Form
    {
        SqlConnection con = new SqlConnection("Server=localhost\\SQLEXPRESS;Database=ParkingAutomationDB;Trusted_Connection=True;");

        TextBox txtPlate = new TextBox();
        TextBox txtBrand = new TextBox();
        TextBox txtColor = new TextBox();
        TextBox txtVehicleType = new TextBox();
        TextBox txtSpotNumber = new TextBox();

        Button btnSave = new Button();
        Button btnClear = new Button();
        Button btnBack = new Button();

        public FrmVehicleEntry()
        {
            InitializeComponent();
            CreateVehicleEntryScreen();
        }

        private void CreateVehicleEntryScreen()
        {
            this.Text = "Araç Giriş";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Size = new Size(850, 620);
            this.BackColor = Color.FromArgb(245, 247, 250);

            Label title = new Label();
            title.Text = "ARAÇ GİRİŞ";
            title.Font = new Font("Arial", 24, FontStyle.Bold);
            title.ForeColor = Color.FromArgb(30, 50, 80);
            title.Location = new Point(300, 30);
            title.Size = new Size(300, 45);
            this.Controls.Add(title);

            Label subtitle = new Label();
            subtitle.Text = "Yeni araç kaydı oluşturun.";
            subtitle.Font = new Font("Arial", 10);
            subtitle.ForeColor = Color.Gray;
            subtitle.Location = new Point(305, 75);
            subtitle.Size = new Size(250, 25);
            this.Controls.Add(subtitle);

            Panel card = new Panel();
            card.Location = new Point(140, 130);
            card.Size = new Size(540, 360);
            card.BackColor = Color.White;
            card.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(card);

            AddLabel(card, "Plaka", 50, 40);
            AddTextBox(card, txtPlate, 220, 35);

            AddLabel(card, "Marka / Model", 50, 95);
            AddTextBox(card, txtBrand, 220, 90);

            AddLabel(card, "Renk", 50, 150);
            AddTextBox(card, txtColor, 220, 145);

            AddLabel(card, "Araç Türü", 50, 205);
            AddTextBox(card, txtVehicleType, 220, 200);

            AddLabel(card, "Park Yeri", 50, 260);
            AddTextBox(card, txtSpotNumber, 220, 255);

            btnSave.Text = "Kaydet";
            btnSave.Location = new Point(160, 520);
            btnSave.Size = new Size(150, 45);
            StyleButton(btnSave, Color.FromArgb(46, 204, 113));
            btnSave.Click += btnSave_Click;
            this.Controls.Add(btnSave);

            btnClear.Text = "Temizle";
            btnClear.Location = new Point(340, 520);
            btnClear.Size = new Size(150, 45);
            StyleButton(btnClear, Color.FromArgb(52, 152, 219));
            btnClear.Click += btnClear_Click;
            this.Controls.Add(btnClear);

            btnBack.Text = "Geri Dön";
            btnBack.Location = new Point(520, 520);
            btnBack.Size = new Size(150, 45);
            StyleButton(btnBack, Color.FromArgb(231, 76, 60));
            btnBack.Click += btnBack_Click;
            this.Controls.Add(btnBack);
        }

        private void AddLabel(Panel panel, string text, int x, int y)
        {
            Label lbl = new Label();
            lbl.Text = text;
            lbl.Font = new Font("Arial", 10, FontStyle.Bold);
            lbl.ForeColor = Color.FromArgb(30, 50, 80);
            lbl.Location = new Point(x, y);
            lbl.Size = new Size(150, 25);
            panel.Controls.Add(lbl);
        }

        private void AddTextBox(Panel panel, TextBox txt, int x, int y)
        {
            txt.Location = new Point(x, y);
            txt.Size = new Size(220, 30);
            txt.Font = new Font("Arial", 10);
            panel.Controls.Add(txt);
        }

        private void StyleButton(Button btn, Color color)
        {
            btn.BackColor = color;
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Font = new Font("Arial", 10, FontStyle.Bold);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (txtPlate.Text == "" || txtSpotNumber.Text == "")
            {
                MessageBox.Show("Plaka ve park yeri boş bırakılamaz.");
                return;
            }

            string plate = txtPlate.Text.ToUpper();
            string spotNumber = txtSpotNumber.Text.ToUpper();

            con.Open();

            SqlCommand checkCarCmd = new SqlCommand(
                @"SELECT COUNT(*) 
                  FROM Vehicles v
                  INNER JOIN ParkingTransactions pt ON v.VehicleID = pt.VehicleID
                  WHERE v.Plate = @plate AND pt.ExitTime IS NULL", con);

            checkCarCmd.Parameters.AddWithValue("@plate", plate);

            int existingCar = Convert.ToInt32(checkCarCmd.ExecuteScalar());

            if (existingCar > 0)
            {
                con.Close();
                MessageBox.Show("Bu araç zaten otopark içinde görünüyor.");
                return;
            }

            SqlCommand checkSpotCmd = new SqlCommand(
                @"SELECT COUNT(*)
                  FROM ParkingSpots ps
                  INNER JOIN ParkingTransactions pt ON ps.SpotID = pt.SpotID
                  WHERE ps.SpotNumber = @spotNumber AND pt.ExitTime IS NULL", con);

            checkSpotCmd.Parameters.AddWithValue("@spotNumber", spotNumber);

            int existingSpot = Convert.ToInt32(checkSpotCmd.ExecuteScalar());

            if (existingSpot > 0)
            {
                con.Close();
                MessageBox.Show("Bu park yeri dolu.");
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

            SqlCommand spotCmd = new SqlCommand(
                "INSERT INTO ParkingSpots (SpotNumber, Status) OUTPUT INSERTED.SpotID VALUES (@spot, 'Dolu')",
                con);

            spotCmd.Parameters.AddWithValue("@spot", spotNumber);

            int spotId = (int)spotCmd.ExecuteScalar();

            SqlCommand transCmd = new SqlCommand(
                "INSERT INTO ParkingTransactions (VehicleID, SpotID, EntryTime, IsPaid) VALUES (@vehicleId, @spotId, @entryTime, 0)",
                con);

            transCmd.Parameters.AddWithValue("@vehicleId", vehicleId);
            transCmd.Parameters.AddWithValue("@spotId", spotId);
            transCmd.Parameters.AddWithValue("@entryTime", DateTime.Now);

            transCmd.ExecuteNonQuery();

            con.Close();

            MessageBox.Show("Araç girişi başarıyla kaydedildi.");

            ClearInputs();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearInputs();
        }

        private void ClearInputs()
        {
            txtPlate.Clear();
            txtBrand.Clear();
            txtColor.Clear();
            txtVehicleType.Clear();
            txtSpotNumber.Clear();
            txtPlate.Focus();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}