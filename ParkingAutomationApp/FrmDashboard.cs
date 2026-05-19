using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace ParkingAutomationApp
{
    public partial class FrmDashboard : Form
    {
        SqlConnection con = new SqlConnection("Server=localhost\\SQLEXPRESS;Database=ParkingAutomationDB;Trusted_Connection=True;");

        bool darkMode = false;

        Label lblClock = new Label();
        Timer clockTimer = new Timer();

        public FrmDashboard()
        {
            InitializeComponent();
            CreateDashboard();
        }

        private void CreateDashboard()
        {
            this.Controls.Clear();

            this.Text = "Otopark Otomasyon Sistemi";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Size = new Size(1100, 720);
            this.BackColor = darkMode ? Color.FromArgb(30, 30, 30) : Color.FromArgb(245, 247, 250);

            Panel sidebar = new Panel();
            sidebar.Location = new Point(0, 0);
            sidebar.Size = new Size(230, 720);
            sidebar.BackColor = Color.FromArgb(25, 42, 86);
            this.Controls.Add(sidebar);

            Label logo = new Label();
            logo.Text = "PARKING\nSYSTEM";
            logo.Font = new Font("Arial", 18, FontStyle.Bold);
            logo.ForeColor = Color.White;
            logo.Location = new Point(25, 30);
            logo.Size = new Size(180, 70);
            sidebar.Controls.Add(logo);

            Label menuTitle = new Label();
            menuTitle.Text = "MENÜ";
            menuTitle.Font = new Font("Arial", 9, FontStyle.Bold);
            menuTitle.ForeColor = Color.LightGray;
            menuTitle.Location = new Point(25, 120);
            menuTitle.Size = new Size(150, 25);
            sidebar.Controls.Add(menuTitle);

            CreateSidebarButton(sidebar, "Araç Giriş", 160, btnVehicleEntry_Click);
            CreateSidebarButton(sidebar, "Araç Çıkış", 215, btnVehicleExit_Click);
            CreateSidebarButton(sidebar, "Araç Listesi", 270, btnVehicleList_Click);
            CreateSidebarButton(sidebar, "Abone İşlemleri", 325, btnSubscribers_Click);
            CreateSidebarButton(sidebar, "Raporlar", 380, btnReports_Click);
            CreateSidebarButton(sidebar, "Kullanıcı Yönetimi", 435, btnUsers_Click);
            CreateSidebarButton(sidebar, "Park Haritası", 490, btnParkingMap_Click);
            CreateSidebarButton(sidebar, "Çıkış Yap", 545, btnLogout_Click);
            CreateSidebarButton(sidebar, darkMode ? "Light Mode" : "Dark Mode", 600, btnDarkMode_Click);
            Label title = new Label();
            title.Text = "Ana Panel";
            title.Font = new Font("Arial", 24, FontStyle.Bold);
            title.ForeColor = darkMode ? Color.White : Color.FromArgb(30, 50, 80);
            title.Location = new Point(270, 35);
            title.Size = new Size(300, 45);
            this.Controls.Add(title);

            Label subtitle = new Label();
            subtitle.Text = "Otopark durumunu ve işlemleri buradan yönetebilirsiniz.";
            subtitle.Font = new Font("Arial", 10, FontStyle.Regular);
            subtitle.ForeColor = darkMode ? Color.LightGray : Color.Gray;
            subtitle.Location = new Point(275, 80);
            subtitle.Size = new Size(500, 25);
            this.Controls.Add(subtitle);

            AddClock();

            CreateInfoCard("Toplam Araç", GetCount("SELECT COUNT(*) FROM Vehicles").ToString(), 270, 130, Color.FromArgb(52, 152, 219));
            CreateInfoCard("İçerideki Araç", GetCount("SELECT COUNT(*) FROM ParkingTransactions WHERE ExitTime IS NULL").ToString(), 480, 130, Color.FromArgb(46, 204, 113));
            CreateInfoCard("Çıkış Yapan", GetCount("SELECT COUNT(*) FROM ParkingTransactions WHERE ExitTime IS NOT NULL").ToString(), 690, 130, Color.FromArgb(241, 196, 15));
            CreateInfoCard("Toplam Gelir", GetDecimal("SELECT ISNULL(SUM(PaymentAmount),0) FROM Payments").ToString("0.00") + " TL", 900, 130, Color.FromArgb(231, 76, 60));

            Label quickTitle = new Label();
            quickTitle.Text = "Hızlı İşlemler";
            quickTitle.Font = new Font("Arial", 16, FontStyle.Bold);
            quickTitle.ForeColor = darkMode ? Color.White : Color.FromArgb(30, 50, 80);
            quickTitle.Location = new Point(270, 280);
            quickTitle.Size = new Size(250, 35);
            this.Controls.Add(quickTitle);

            CreateActionButton("Araç Giriş", "Yeni araç kaydı oluştur", 270, 330, btnVehicleEntry_Click);
            CreateActionButton("Araç Çıkış", "Ücret hesapla ve çıkış yap", 530, 330, btnVehicleExit_Click);
            CreateActionButton("Araç Listesi", "Tüm araç kayıtlarını görüntüle", 790, 330, btnVehicleList_Click);

            CreateActionButton("Abone İşlemleri", "Abone araçları yönet", 270, 460, btnSubscribers_Click);
            CreateActionButton("Raporlar", "Gelir ve araç raporlarını gör", 530, 460, btnReports_Click);
            CreateActionButton("Kullanıcı Yönetimi", "Sistem kullanıcılarını düzenle", 790, 460, btnUsers_Click);

            CreateOccupancyPanel(270, 590);
        }

        private void AddClock()
        {
            lblClock = new Label();

            lblClock.Text = DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss");
            lblClock.Font = new Font("Arial", 11, FontStyle.Bold);
            lblClock.ForeColor = Color.White;
            lblClock.BackColor = Color.FromArgb(25, 42, 86);
            lblClock.BorderStyle = BorderStyle.FixedSingle;
            lblClock.Location = new Point(830, 40);
            lblClock.Size = new Size(220, 35);
            lblClock.TextAlign = ContentAlignment.MiddleCenter;

            this.Controls.Add(lblClock);
            lblClock.BringToFront();

            clockTimer.Stop();
            clockTimer.Tick -= clockTimer_Tick;
            clockTimer.Interval = 1000;
            clockTimer.Tick += clockTimer_Tick;
            clockTimer.Start();
        }

        private void clockTimer_Tick(object sender, EventArgs e)
        {
            lblClock.Text = DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss");
        }

        private void CreateSidebarButton(Panel sidebar, string text, int y, EventHandler clickEvent)
        {
            Button btn = new Button();
            btn.Text = text;
            btn.Location = new Point(20, y);
            btn.Size = new Size(185, 40);
            btn.BackColor = Color.FromArgb(35, 55, 110);
            btn.ForeColor = Color.White;
            btn.Font = new Font("Arial", 10, FontStyle.Bold);
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.TextAlign = ContentAlignment.MiddleLeft;
            btn.Padding = new Padding(12, 0, 0, 0);
            btn.Click += clickEvent;
            sidebar.Controls.Add(btn);
        }

        private void CreateInfoCard(string title, string value, int x, int y, Color accentColor)
        {
            Panel card = new Panel();
            card.Location = new Point(x, y);
            card.Size = new Size(180, 115);
            card.BackColor = darkMode ? Color.FromArgb(45, 45, 45) : Color.White;
            card.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(card);

            Panel accent = new Panel();
            accent.Location = new Point(0, 0);
            accent.Size = new Size(180, 8);
            accent.BackColor = accentColor;
            card.Controls.Add(accent);

            Label lblTitle = new Label();
            lblTitle.Text = title;
            lblTitle.Font = new Font("Arial", 10, FontStyle.Bold);
            lblTitle.ForeColor = darkMode ? Color.LightGray : Color.Gray;
            lblTitle.Location = new Point(15, 25);
            lblTitle.Size = new Size(150, 25);
            card.Controls.Add(lblTitle);

            Label lblValue = new Label();
            lblValue.Text = value;
            lblValue.Font = new Font("Arial", 17, FontStyle.Bold);
            lblValue.ForeColor = darkMode ? Color.White : Color.FromArgb(30, 50, 80);
            lblValue.Location = new Point(15, 60);
            lblValue.Size = new Size(160, 35);
            card.Controls.Add(lblValue);
        }

        private void CreateActionButton(string title, string description, int x, int y, EventHandler clickEvent)
        {
            Button btn = new Button();
            btn.Location = new Point(x, y);
            btn.Size = new Size(220, 90);
            btn.BackColor = darkMode ? Color.FromArgb(45, 45, 45) : Color.White;
            btn.ForeColor = darkMode ? Color.White : Color.FromArgb(30, 50, 80);
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderColor = darkMode ? Color.DimGray : Color.LightGray;
            btn.Font = new Font("Arial", 11, FontStyle.Bold);
            btn.Text = title + "\n" + description;
            btn.Click += clickEvent;
            this.Controls.Add(btn);
        }

        private void CreateOccupancyPanel(int x, int y)
        {
            int totalCapacity = 100;

            int occupied = GetCount("SELECT COUNT(*) FROM ParkingTransactions WHERE ExitTime IS NULL");
            int empty = totalCapacity - occupied;

            if (empty < 0)
                empty = 0;

            int occupancyRate = 0;

            if (totalCapacity > 0)
                occupancyRate = (occupied * 100) / totalCapacity;

            if (occupancyRate > 100)
                occupancyRate = 100;

            Panel panel = new Panel();
            panel.Location = new Point(x, y);
            panel.Size = new Size(820, 90);
            panel.BackColor = darkMode ? Color.FromArgb(45, 45, 45) : Color.White;
            panel.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(panel);

            Label title = new Label();
            title.Text = "Otopark Doluluk Durumu";
            title.Font = new Font("Arial", 12, FontStyle.Bold);
            title.ForeColor = darkMode ? Color.White : Color.FromArgb(30, 50, 80);
            title.Location = new Point(20, 15);
            title.Size = new Size(250, 25);
            panel.Controls.Add(title);

            Label info = new Label();
            info.Text = "Toplam Kapasite: " + totalCapacity +
                        "   |   Dolu: " + occupied +
                        "   |   Boş: " + empty +
                        "   |   Doluluk: %" + occupancyRate;

            info.Font = new Font("Arial", 10, FontStyle.Regular);
            info.ForeColor = darkMode ? Color.LightGray : Color.Gray;
            info.Location = new Point(20, 45);
            info.Size = new Size(500, 25);
            panel.Controls.Add(info);

            ProgressBar occupancyBar = new ProgressBar();
            occupancyBar.Location = new Point(540, 32);
            occupancyBar.Size = new Size(240, 28);
            occupancyBar.Maximum = 100;
            occupancyBar.Value = occupancyRate;
            panel.Controls.Add(occupancyBar);
        }

        private int GetCount(string query)
        {
            con.Open();
            SqlCommand cmd = new SqlCommand(query, con);
            int result = Convert.ToInt32(cmd.ExecuteScalar());
            con.Close();

            return result;
        }

        private decimal GetDecimal(string query)
        {
            con.Open();
            SqlCommand cmd = new SqlCommand(query, con);
            decimal result = Convert.ToDecimal(cmd.ExecuteScalar());
            con.Close();

            return result;
        }

        private void btnVehicleEntry_Click(object sender, EventArgs e)
        {
            FrmVehicleEntry entryForm = new FrmVehicleEntry();
            entryForm.ShowDialog();

            CreateDashboard();
        }

        private void btnVehicleExit_Click(object sender, EventArgs e)
        {
            FrmVehicleExit exitForm = new FrmVehicleExit();
            exitForm.ShowDialog();

            CreateDashboard();
        }

        private void btnVehicleList_Click(object sender, EventArgs e)
        {
            FrmVehicleList listForm = new FrmVehicleList();
            listForm.ShowDialog();

            CreateDashboard();
        }

        private void btnSubscribers_Click(object sender, EventArgs e)
        {
            FrmSubscribers subscribersForm = new FrmSubscribers();
            subscribersForm.ShowDialog();

            CreateDashboard();
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            FrmReports reportsForm = new FrmReports();
            reportsForm.ShowDialog();

            CreateDashboard();
        }

        private void btnUsers_Click(object sender, EventArgs e)
        {
            FrmUsers usersForm = new FrmUsers();
            usersForm.ShowDialog();

            CreateDashboard();
        }

        private void btnDarkMode_Click(object sender, EventArgs e)
        {
            darkMode = !darkMode;
            CreateDashboard();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            clockTimer.Stop();

            this.Close();

            Form1 login = new Form1();
            login.Show();
        }
        private void btnParkingMap_Click(object sender, EventArgs e)
        {
            FrmParkingMap parkingMapForm = new FrmParkingMap();
            parkingMapForm.ShowDialog();

            CreateDashboard();
        }
    }
}