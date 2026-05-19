using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace ParkingAutomationApp
{
    public partial class FrmVehicleExit : Form
    {
        SqlConnection con = new SqlConnection("Server=localhost\\SQLEXPRESS;Database=ParkingAutomationDB;Trusted_Connection=True;");

        TextBox txtPlate = new TextBox();
        Label lblInfo = new Label();
        Label lblFee = new Label();

        ComboBox cmbPaymentType = new ComboBox();

        Button btnFind = new Button();
        Button btnExitVehicle = new Button();
        Button btnBack = new Button();

        int transactionId = 0;
        int spotId = 0;

        DateTime entryTime;
        decimal calculatedFee = 0;
        bool isSubscriberVehicle = false;

        public FrmVehicleExit()
        {
            InitializeComponent();
            CreateExitScreen();
        }

        private void CreateExitScreen()
        {
            this.Text = "Araç Çıkış";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Size = new Size(850, 670);
            this.BackColor = Color.FromArgb(245, 247, 250);

            Label title = new Label();
            title.Text = "ARAÇ ÇIKIŞ";
            title.Font = new Font("Arial", 24, FontStyle.Bold);
            title.ForeColor = Color.FromArgb(30, 50, 80);
            title.Location = new Point(300, 30);
            title.Size = new Size(300, 45);
            this.Controls.Add(title);

            Label subtitle = new Label();
            subtitle.Text = "Plaka ile araç sorgulayın, ödeme yöntemini seçin ve çıkış işlemini tamamlayın.";
            subtitle.Font = new Font("Arial", 10);
            subtitle.ForeColor = Color.Gray;
            subtitle.Location = new Point(205, 75);
            subtitle.Size = new Size(520, 25);
            this.Controls.Add(subtitle);

            Panel searchCard = new Panel();
            searchCard.Location = new Point(140, 125);
            searchCard.Size = new Size(560, 90);
            searchCard.BackColor = Color.White;
            searchCard.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(searchCard);

            Label lblPlate = new Label();
            lblPlate.Text = "Plaka";
            lblPlate.Font = new Font("Arial", 10, FontStyle.Bold);
            lblPlate.ForeColor = Color.FromArgb(30, 50, 80);
            lblPlate.Location = new Point(35, 32);
            lblPlate.Size = new Size(80, 25);
            searchCard.Controls.Add(lblPlate);

            txtPlate.Location = new Point(120, 28);
            txtPlate.Size = new Size(250, 30);
            txtPlate.Font = new Font("Arial", 10);
            searchCard.Controls.Add(txtPlate);

            btnFind.Text = "Ara";
            btnFind.Location = new Point(395, 25);
            btnFind.Size = new Size(110, 35);
            StyleButton(btnFind, Color.FromArgb(52, 152, 219));
            btnFind.Click += btnFind_Click;
            searchCard.Controls.Add(btnFind);

            Panel infoCard = new Panel();
            infoCard.Location = new Point(140, 245);
            infoCard.Size = new Size(560, 190);
            infoCard.BackColor = Color.White;
            infoCard.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(infoCard);

            Label infoTitle = new Label();
            infoTitle.Text = "Araç Bilgileri";
            infoTitle.Font = new Font("Arial", 12, FontStyle.Bold);
            infoTitle.ForeColor = Color.FromArgb(30, 50, 80);
            infoTitle.Location = new Point(25, 20);
            infoTitle.Size = new Size(200, 25);
            infoCard.Controls.Add(infoTitle);

            lblInfo.Text = "Araç bilgileri burada görünecek.";
            lblInfo.Location = new Point(25, 55);
            lblInfo.Size = new Size(500, 105);
            lblInfo.Font = new Font("Arial", 10, FontStyle.Regular);
            lblInfo.ForeColor = Color.FromArgb(60, 60, 60);
            infoCard.Controls.Add(lblInfo);

            Panel paymentCard = new Panel();
            paymentCard.Location = new Point(140, 455);
            paymentCard.Size = new Size(560, 90);
            paymentCard.BackColor = Color.White;
            paymentCard.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(paymentCard);

            Label lblPayment = new Label();
            lblPayment.Text = "Ödeme Yöntemi";
            lblPayment.Font = new Font("Arial", 10, FontStyle.Bold);
            lblPayment.ForeColor = Color.FromArgb(30, 50, 80);
            lblPayment.Location = new Point(25, 20);
            lblPayment.Size = new Size(150, 25);
            paymentCard.Controls.Add(lblPayment);

            cmbPaymentType.Location = new Point(180, 17);
            cmbPaymentType.Size = new Size(160, 30);
            cmbPaymentType.Font = new Font("Arial", 10);
            cmbPaymentType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPaymentType.Items.Add("Nakit");
            cmbPaymentType.Items.Add("Kart");
            cmbPaymentType.Items.Add("Havale/EFT");
            cmbPaymentType.SelectedIndex = 0;
            paymentCard.Controls.Add(cmbPaymentType);

            lblFee.Text = "Ücret: 0 TL";
            lblFee.Location = new Point(25, 52);
            lblFee.Size = new Size(500, 30);
            lblFee.Font = new Font("Arial", 14, FontStyle.Bold);
            lblFee.ForeColor = Color.FromArgb(231, 76, 60);
            paymentCard.Controls.Add(lblFee);

            btnExitVehicle.Text = "Çıkış Yap";
            btnExitVehicle.Location = new Point(170, 575);
            btnExitVehicle.Size = new Size(170, 45);
            StyleButton(btnExitVehicle, Color.FromArgb(46, 204, 113));
            btnExitVehicle.Click += btnExitVehicle_Click;
            this.Controls.Add(btnExitVehicle);

            btnBack.Text = "Geri Dön";
            btnBack.Location = new Point(500, 575);
            btnBack.Size = new Size(170, 45);
            StyleButton(btnBack, Color.FromArgb(231, 76, 60));
            btnBack.Click += btnBack_Click;
            this.Controls.Add(btnBack);
        }

        private void StyleButton(Button btn, Color color)
        {
            btn.BackColor = color;
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Font = new Font("Arial", 10, FontStyle.Bold);
        }

        private void btnFind_Click(object sender, EventArgs e)
        {
            if (txtPlate.Text == "")
            {
                MessageBox.Show("Lütfen plaka giriniz.");
                return;
            }

            con.Open();

            SqlCommand cmd = new SqlCommand(
                @"SELECT TOP 1 
                    pt.TransactionID,
                    ps.SpotID,
                    v.Plate,
                    v.Brand,
                    v.Color,
                    v.VehicleType,
                    ps.SpotNumber,
                    pt.EntryTime
                  FROM ParkingTransactions pt
                  INNER JOIN Vehicles v ON pt.VehicleID = v.VehicleID
                  INNER JOIN ParkingSpots ps ON pt.SpotID = ps.SpotID
                  WHERE v.Plate = @plate AND pt.ExitTime IS NULL
                  ORDER BY pt.EntryTime DESC", con);

            cmd.Parameters.AddWithValue("@plate", txtPlate.Text.ToUpper());

            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                transactionId = Convert.ToInt32(dr["TransactionID"]);
                spotId = Convert.ToInt32(dr["SpotID"]);
                entryTime = Convert.ToDateTime(dr["EntryTime"]);

                string plate = dr["Plate"].ToString();
                string brand = dr["Brand"].ToString();
                string color = dr["Color"].ToString();
                string vehicleType = dr["VehicleType"].ToString();
                string spotNumber = dr["SpotNumber"].ToString();

                dr.Close();

                SqlCommand subscriberCheckCmd = new SqlCommand(
                    @"SELECT COUNT(*) 
                      FROM Subscribers s
                      INNER JOIN Vehicles v ON s.VehicleID = v.VehicleID
                      WHERE v.Plate=@plate 
                      AND s.EndDate >= CAST(GETDATE() AS DATE)", con);

                subscriberCheckCmd.Parameters.AddWithValue("@plate", txtPlate.Text.ToUpper());

                int subscriberCount = Convert.ToInt32(subscriberCheckCmd.ExecuteScalar());

                if (subscriberCount > 0)
                {
                    isSubscriberVehicle = true;
                    calculatedFee = 0;

                    cmbPaymentType.Items.Clear();
                    cmbPaymentType.Items.Add("Abone");
                    cmbPaymentType.SelectedIndex = 0;
                    cmbPaymentType.Enabled = false;
                }
                else
                {
                    isSubscriberVehicle = false;

                    cmbPaymentType.Enabled = true;
                    cmbPaymentType.Items.Clear();
                    cmbPaymentType.Items.Add("Nakit");
                    cmbPaymentType.Items.Add("Kart");
                    cmbPaymentType.Items.Add("Havale/EFT");
                    cmbPaymentType.SelectedIndex = 0;

                    TimeSpan duration = DateTime.Now - entryTime;
                    double totalHours = Math.Ceiling(duration.TotalHours);

                    if (totalHours < 1)
                        totalHours = 1;

                    calculatedFee = Convert.ToDecimal(totalHours * 50);
                }

                lblInfo.Text =
                    "Plaka: " + plate + "\n" +
                    "Marka / Model: " + brand + "\n" +
                    "Renk: " + color + "\n" +
                    "Araç Türü: " + vehicleType + "\n" +
                    "Park Yeri: " + spotNumber + "\n" +
                    "Giriş Saati: " + entryTime.ToString();

                if (isSubscriberVehicle)
                {
                    lblFee.Text = "Ücret: 0 TL - Abone Araç";
                    lblFee.ForeColor = Color.FromArgb(46, 204, 113);
                }
                else
                {
                    lblFee.Text = "Ücret: " + calculatedFee.ToString("0.00") + " TL";
                    lblFee.ForeColor = Color.FromArgb(231, 76, 60);
                }
            }
            else
            {
                dr.Close();

                MessageBox.Show("Bu plakaya ait içeride araç bulunamadı.");

                transactionId = 0;
                spotId = 0;
                calculatedFee = 0;
                isSubscriberVehicle = false;

                lblInfo.Text = "Araç bilgileri burada görünecek.";
                lblFee.Text = "Ücret: 0 TL";
                lblFee.ForeColor = Color.FromArgb(231, 76, 60);

                cmbPaymentType.Enabled = true;
                cmbPaymentType.Items.Clear();
                cmbPaymentType.Items.Add("Nakit");
                cmbPaymentType.Items.Add("Kart");
                cmbPaymentType.Items.Add("Havale/EFT");
                cmbPaymentType.SelectedIndex = 0;
            }

            con.Close();
        }

        private void btnExitVehicle_Click(object sender, EventArgs e)
        {
            if (transactionId == 0)
            {
                MessageBox.Show("Önce araç araması yapınız.");
                return;
            }

            string selectedPaymentType = cmbPaymentType.SelectedItem.ToString();

            con.Open();

            SqlCommand cmd = new SqlCommand(
                @"UPDATE ParkingTransactions
                  SET ExitTime=@exitTime,
                      Fee=@fee,
                      IsPaid=1
                  WHERE TransactionID=@transactionId", con);

            cmd.Parameters.AddWithValue("@exitTime", DateTime.Now);
            cmd.Parameters.AddWithValue("@fee", calculatedFee);
            cmd.Parameters.AddWithValue("@transactionId", transactionId);
            cmd.ExecuteNonQuery();

            SqlCommand spotUpdateCmd = new SqlCommand(
                "UPDATE ParkingSpots SET Status='Boş' WHERE SpotID=@spotId", con);

            spotUpdateCmd.Parameters.AddWithValue("@spotId", spotId);
            spotUpdateCmd.ExecuteNonQuery();

            SqlCommand paymentCmd = new SqlCommand(
                @"INSERT INTO Payments
                  (TransactionID, PaymentAmount, PaymentDate, PaymentType)
                  VALUES
                  (@transactionId, @amount, @date, @type)", con);

            paymentCmd.Parameters.AddWithValue("@transactionId", transactionId);
            paymentCmd.Parameters.AddWithValue("@amount", calculatedFee);
            paymentCmd.Parameters.AddWithValue("@date", DateTime.Now);
            paymentCmd.Parameters.AddWithValue("@type", selectedPaymentType);
            paymentCmd.ExecuteNonQuery();

            con.Close();

            MessageBox.Show("Araç çıkışı yapıldı. Ödeme yöntemi: " + selectedPaymentType);

            ResetScreen();
        }

        private void ResetScreen()
        {
            transactionId = 0;
            spotId = 0;
            calculatedFee = 0;
            isSubscriberVehicle = false;

            txtPlate.Clear();

            lblInfo.Text = "Araç bilgileri burada görünecek.";
            lblFee.Text = "Ücret: 0 TL";
            lblFee.ForeColor = Color.FromArgb(231, 76, 60);

            cmbPaymentType.Enabled = true;
            cmbPaymentType.Items.Clear();
            cmbPaymentType.Items.Add("Nakit");
            cmbPaymentType.Items.Add("Kart");
            cmbPaymentType.Items.Add("Havale/EFT");
            cmbPaymentType.SelectedIndex = 0;

            txtPlate.Focus();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}