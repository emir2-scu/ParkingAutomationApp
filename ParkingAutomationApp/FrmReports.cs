using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace ParkingAutomationApp
{
    public partial class FrmReports : Form
    {
        SqlConnection con = new SqlConnection("Server=localhost\\SQLEXPRESS;Database=ParkingAutomationDB;Trusted_Connection=True;");

        Button btnRefresh = new Button();
        Button btnBack = new Button();

        public FrmReports()
        {
            InitializeComponent();
            CreateReportScreen();
        }

        private void CreateReportScreen()
        {
            this.Controls.Clear();

            this.Text = "Raporlar";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Size = new Size(1050, 720);
            this.BackColor = Color.FromArgb(245, 247, 250);

            Label title = new Label();
            title.Text = "RAPORLAR";
            title.Font = new Font("Arial", 24, FontStyle.Bold);
            title.ForeColor = Color.FromArgb(30, 50, 80);
            title.Location = new Point(60, 35);
            title.Size = new Size(300, 45);
            this.Controls.Add(title);

            Label subtitle = new Label();
            subtitle.Text = "Otopark gelir, araç hareketleri ve ödeme yöntemi raporları.";
            subtitle.Font = new Font("Arial", 10);
            subtitle.ForeColor = Color.Gray;
            subtitle.Location = new Point(65, 80);
            subtitle.Size = new Size(520, 25);
            this.Controls.Add(subtitle);

            int totalVehicles = GetCount("SELECT COUNT(*) FROM Vehicles");
            int insideVehicles = GetCount("SELECT COUNT(*) FROM ParkingTransactions WHERE ExitTime IS NULL");
            int exitedVehicles = GetCount("SELECT COUNT(*) FROM ParkingTransactions WHERE ExitTime IS NOT NULL");

            decimal dailyIncome = GetDecimal(
                @"SELECT ISNULL(SUM(PaymentAmount),0)
                  FROM Payments
                  WHERE CAST(PaymentDate AS DATE)=CAST(GETDATE() AS DATE)");

            decimal totalIncome = GetDecimal(
                "SELECT ISNULL(SUM(PaymentAmount),0) FROM Payments");

            decimal cashIncome = GetDecimal(
                "SELECT ISNULL(SUM(PaymentAmount),0) FROM Payments WHERE PaymentType='Nakit'");

            decimal cardIncome = GetDecimal(
                "SELECT ISNULL(SUM(PaymentAmount),0) FROM Payments WHERE PaymentType='Kart'");

            decimal transferIncome = GetDecimal(
                "SELECT ISNULL(SUM(PaymentAmount),0) FROM Payments WHERE PaymentType='Havale/EFT'");

            int subscriberExitCount = GetCount(
                "SELECT COUNT(*) FROM Payments WHERE PaymentType='Abone'");

            CreateInfoCard("Toplam Araç Kaydı", totalVehicles.ToString(), 70, 140, Color.FromArgb(52, 152, 219));
            CreateInfoCard("İçerideki Araç", insideVehicles.ToString(), 370, 140, Color.FromArgb(46, 204, 113));
            CreateInfoCard("Çıkış Yapan Araç", exitedVehicles.ToString(), 670, 140, Color.FromArgb(241, 196, 15));

            CreateInfoCard("Günlük Gelir", dailyIncome.ToString("0.00") + " TL", 70, 300, Color.FromArgb(155, 89, 182));
            CreateInfoCard("Toplam Gelir", totalIncome.ToString("0.00") + " TL", 370, 300, Color.FromArgb(231, 76, 60));
            CreateInfoCard("Abone Çıkış Sayısı", subscriberExitCount.ToString(), 670, 300, Color.FromArgb(52, 73, 94));

            Label paymentTitle = new Label();
            paymentTitle.Text = "Ödeme Yöntemi Dağılımı";
            paymentTitle.Font = new Font("Arial", 16, FontStyle.Bold);
            paymentTitle.ForeColor = Color.FromArgb(30, 50, 80);
            paymentTitle.Location = new Point(70, 455);
            paymentTitle.Size = new Size(350, 35);
            this.Controls.Add(paymentTitle);

            CreatePaymentCard("Nakit Gelir", cashIncome.ToString("0.00") + " TL", 70, 505, Color.FromArgb(46, 204, 113));
            CreatePaymentCard("Kart Gelir", cardIncome.ToString("0.00") + " TL", 370, 505, Color.FromArgb(52, 152, 219));
            CreatePaymentCard("Havale / EFT Gelir", transferIncome.ToString("0.00") + " TL", 670, 505, Color.FromArgb(230, 126, 34));

            btnRefresh.Text = "Yenile";
            btnRefresh.Location = new Point(350, 635);
            btnRefresh.Size = new Size(140, 45);
            StyleButton(btnRefresh, Color.FromArgb(52, 152, 219));
            btnRefresh.Click += btnRefresh_Click;
            this.Controls.Add(btnRefresh);

            btnBack.Text = "Geri Dön";
            btnBack.Location = new Point(530, 635);
            btnBack.Size = new Size(140, 45);
            StyleButton(btnBack, Color.FromArgb(231, 76, 60));
            btnBack.Click += btnBack_Click;
            this.Controls.Add(btnBack);
        }

        private void CreateInfoCard(string title, string value, int x, int y, Color accentColor)
        {
            Panel card = new Panel();
            card.Location = new Point(x, y);
            card.Size = new Size(240, 120);
            card.BackColor = Color.White;
            card.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(card);

            Panel accent = new Panel();
            accent.Location = new Point(0, 0);
            accent.Size = new Size(240, 8);
            accent.BackColor = accentColor;
            card.Controls.Add(accent);

            Label lblTitle = new Label();
            lblTitle.Text = title;
            lblTitle.Font = new Font("Arial", 10, FontStyle.Bold);
            lblTitle.ForeColor = Color.Gray;
            lblTitle.Location = new Point(18, 28);
            lblTitle.Size = new Size(200, 25);
            card.Controls.Add(lblTitle);

            Label lblValue = new Label();
            lblValue.Text = value;
            lblValue.Font = new Font("Arial", 18, FontStyle.Bold);
            lblValue.ForeColor = Color.FromArgb(30, 50, 80);
            lblValue.Location = new Point(18, 65);
            lblValue.Size = new Size(210, 35);
            card.Controls.Add(lblValue);
        }

        private void CreatePaymentCard(string title, string value, int x, int y, Color accentColor)
        {
            Panel card = new Panel();
            card.Location = new Point(x, y);
            card.Size = new Size(240, 90);
            card.BackColor = Color.White;
            card.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(card);

            Panel accent = new Panel();
            accent.Location = new Point(0, 0);
            accent.Size = new Size(240, 6);
            accent.BackColor = accentColor;
            card.Controls.Add(accent);

            Label lblTitle = new Label();
            lblTitle.Text = title;
            lblTitle.Font = new Font("Arial", 10, FontStyle.Bold);
            lblTitle.ForeColor = Color.Gray;
            lblTitle.Location = new Point(18, 22);
            lblTitle.Size = new Size(200, 25);
            card.Controls.Add(lblTitle);

            Label lblValue = new Label();
            lblValue.Text = value;
            lblValue.Font = new Font("Arial", 15, FontStyle.Bold);
            lblValue.ForeColor = Color.FromArgb(30, 50, 80);
            lblValue.Location = new Point(18, 52);
            lblValue.Size = new Size(210, 30);
            card.Controls.Add(lblValue);
        }

        private void StyleButton(Button btn, Color color)
        {
            btn.BackColor = color;
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Font = new Font("Arial", 10, FontStyle.Bold);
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

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            CreateReportScreen();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}