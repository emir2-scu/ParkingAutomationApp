using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace ParkingAutomationApp
{
    public partial class FrmParkingMap : Form
    {
        SqlConnection con = new SqlConnection("Server=localhost\\SQLEXPRESS;Database=ParkingAutomationDB;Trusted_Connection=True;");

        Button btnRefresh = new Button();
        Button btnBack = new Button();

        HashSet<string> occupiedSpots = new HashSet<string>();

        public FrmParkingMap()
        {
            InitializeComponent();
            CreateParkingMapScreen();
        }

        private void CreateParkingMapScreen()
        {
            this.Controls.Clear();

            this.Text = "Park Yeri Haritası";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Size = new Size(1000, 720);
            this.BackColor = Color.FromArgb(245, 247, 250);

            Label title = new Label();
            title.Text = "PARK YERİ HARİTASI";
            title.Font = new Font("Arial", 24, FontStyle.Bold);
            title.ForeColor = Color.FromArgb(30, 50, 80);
            title.Location = new Point(330, 25);
            title.Size = new Size(400, 45);
            this.Controls.Add(title);

            Label subtitle = new Label();
            subtitle.Text = "Yeşil alanlar boş, kırmızı alanlar dolu park yerlerini gösterir. Dolu alana tıklayınca araç bilgisi görünür.";
            subtitle.Font = new Font("Arial", 10);
            subtitle.ForeColor = Color.Gray;
            subtitle.Location = new Point(180, 70);
            subtitle.Size = new Size(700, 25);
            this.Controls.Add(subtitle);

            CreateLegend();

            occupiedSpots = GetOccupiedSpots();

            int startX = 90;
            int startY = 150;

            int buttonWidth = 70;
            int buttonHeight = 42;

            int gapX = 15;
            int gapY = 15;

            string[] rows = { "A", "B", "C", "D", "E", "F", "G", "H", "I", "J" };

            for (int r = 0; r < rows.Length; r++)
            {
                for (int c = 1; c <= 10; c++)
                {
                    string spotNumber = rows[r] + c.ToString();

                    Button spotButton = new Button();
                    spotButton.Text = spotNumber;
                    spotButton.Tag = spotNumber;
                    spotButton.Location = new Point(startX + (c - 1) * (buttonWidth + gapX), startY + r * (buttonHeight + gapY));
                    spotButton.Size = new Size(buttonWidth, buttonHeight);
                    spotButton.FlatStyle = FlatStyle.Flat;
                    spotButton.FlatAppearance.BorderSize = 0;
                    spotButton.Font = new Font("Arial", 9, FontStyle.Bold);
                    spotButton.ForeColor = Color.White;
                    spotButton.Click += SpotButton_Click;

                    if (occupiedSpots.Contains(spotNumber))
                    {
                        spotButton.BackColor = Color.FromArgb(231, 76, 60);
                        spotButton.Text = spotNumber + "\nDOLU";
                    }
                    else
                    {
                        spotButton.BackColor = Color.FromArgb(46, 204, 113);
                        spotButton.Text = spotNumber + "\nBOŞ";
                    }

                    this.Controls.Add(spotButton);
                }
            }

            btnRefresh.Text = "Yenile";
            btnRefresh.Location = new Point(350, 640);
            btnRefresh.Size = new Size(130, 40);
            StyleButton(btnRefresh, Color.FromArgb(52, 152, 219));
            btnRefresh.Click += btnRefresh_Click;
            this.Controls.Add(btnRefresh);

            btnBack.Text = "Geri Dön";
            btnBack.Location = new Point(520, 640);
            btnBack.Size = new Size(130, 40);
            StyleButton(btnBack, Color.FromArgb(231, 76, 60));
            btnBack.Click += btnBack_Click;
            this.Controls.Add(btnBack);
        }

        private void SpotButton_Click(object sender, EventArgs e)
        {
            Button clickedButton = sender as Button;

            if (clickedButton == null)
                return;

            string spotNumber = clickedButton.Tag.ToString();

            if (!occupiedSpots.Contains(spotNumber))
            {
                MessageBox.Show(
                    spotNumber + " park yeri şu anda boş.",
                    "Park Yeri Bilgisi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            ShowVehicleInfo(spotNumber);
        }

        private void ShowVehicleInfo(string spotNumber)
        {
            con.Open();

            SqlCommand cmd = new SqlCommand(
                @"SELECT TOP 1
                    v.Plate,
                    v.Brand,
                    v.Color,
                    v.VehicleType,
                    ps.SpotNumber,
                    pt.EntryTime
                  FROM ParkingTransactions pt
                  INNER JOIN Vehicles v ON pt.VehicleID = v.VehicleID
                  INNER JOIN ParkingSpots ps ON pt.SpotID = ps.SpotID
                  WHERE ps.SpotNumber=@spotNumber AND pt.ExitTime IS NULL
                  ORDER BY pt.EntryTime DESC", con);

            cmd.Parameters.AddWithValue("@spotNumber", spotNumber);

            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                DateTime entryTime = Convert.ToDateTime(dr["EntryTime"]);
                TimeSpan duration = DateTime.Now - entryTime;

                string durationText = "";

                if (duration.TotalHours >= 1)
                {
                    durationText = ((int)duration.TotalHours).ToString() + " saat " + duration.Minutes.ToString() + " dakika";
                }
                else
                {
                    durationText = duration.Minutes.ToString() + " dakika";
                }

                string info =
                    "Park Yeri: " + dr["SpotNumber"].ToString() + "\n\n" +
                    "Plaka: " + dr["Plate"].ToString() + "\n" +
                    "Marka / Model: " + dr["Brand"].ToString() + "\n" +
                    "Renk: " + dr["Color"].ToString() + "\n" +
                    "Araç Türü: " + dr["VehicleType"].ToString() + "\n\n" +
                    "Giriş Saati: " + entryTime.ToString() + "\n" +
                    "İçeride Kalma Süresi: " + durationText;

                dr.Close();
                con.Close();

                MessageBox.Show(
                    info,
                    "Araç Bilgisi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            else
            {
                dr.Close();
                con.Close();

                MessageBox.Show(
                    spotNumber + " park yerinde aktif araç bulunamadı.",
                    "Park Yeri Bilgisi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void CreateLegend()
        {
            Panel greenBox = new Panel();
            greenBox.Location = new Point(330, 110);
            greenBox.Size = new Size(25, 25);
            greenBox.BackColor = Color.FromArgb(46, 204, 113);
            this.Controls.Add(greenBox);

            Label lblEmpty = new Label();
            lblEmpty.Text = "Boş";
            lblEmpty.Location = new Point(365, 112);
            lblEmpty.Size = new Size(60, 25);
            lblEmpty.Font = new Font("Arial", 10, FontStyle.Bold);
            lblEmpty.ForeColor = Color.FromArgb(30, 50, 80);
            this.Controls.Add(lblEmpty);

            Panel redBox = new Panel();
            redBox.Location = new Point(450, 110);
            redBox.Size = new Size(25, 25);
            redBox.BackColor = Color.FromArgb(231, 76, 60);
            this.Controls.Add(redBox);

            Label lblFull = new Label();
            lblFull.Text = "Dolu";
            lblFull.Location = new Point(485, 112);
            lblFull.Size = new Size(70, 25);
            lblFull.Font = new Font("Arial", 10, FontStyle.Bold);
            lblFull.ForeColor = Color.FromArgb(30, 50, 80);
            this.Controls.Add(lblFull);
        }

        private HashSet<string> GetOccupiedSpots()
        {
            HashSet<string> spots = new HashSet<string>();

            con.Open();

            SqlCommand cmd = new SqlCommand(
                @"SELECT ps.SpotNumber
                  FROM ParkingSpots ps
                  INNER JOIN ParkingTransactions pt ON ps.SpotID = pt.SpotID
                  WHERE pt.ExitTime IS NULL", con);

            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                spots.Add(dr["SpotNumber"].ToString().ToUpper());
            }

            dr.Close();
            con.Close();

            return spots;
        }

        private void StyleButton(Button btn, Color color)
        {
            btn.BackColor = color;
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Font = new Font("Arial", 10, FontStyle.Bold);
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            CreateParkingMapScreen();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}