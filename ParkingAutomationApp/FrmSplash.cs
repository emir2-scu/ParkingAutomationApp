using System;
using System.Drawing;
using System.Windows.Forms;

namespace ParkingAutomationApp
{
    public partial class FrmSplash : Form
    {
        Timer timer = new Timer();
        ProgressBar progressBar = new ProgressBar();

        Label lblTitle = new Label();
        Label lblSubtitle = new Label();
        Label lblPercent = new Label();

        int progressValue = 0;

        public FrmSplash()
        {
            InitializeComponent();
            CreateSplashScreen();
        }

        private void CreateSplashScreen()
        {
            this.Text = "Loading";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Size = new Size(760, 460);
            this.FormBorderStyle = FormBorderStyle.None;
            this.BackColor = Color.FromArgb(25, 42, 86);

            Panel accent = new Panel();
            accent.Location = new Point(0, 0);
            accent.Size = new Size(760, 12);
            accent.BackColor = Color.FromArgb(52, 152, 219);
            this.Controls.Add(accent);

            lblTitle.Text = "PARKING SYSTEM";
            lblTitle.Font = new Font("Arial", 30, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(140, 125);
            lblTitle.Size = new Size(480, 60);
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            this.Controls.Add(lblTitle);

            lblSubtitle.Text = "Otopark yönetimi başlatılıyor...";
            lblSubtitle.Font = new Font("Arial", 11, FontStyle.Regular);
            lblSubtitle.ForeColor = Color.LightGray;
            lblSubtitle.Location = new Point(210, 190);
            lblSubtitle.Size = new Size(340, 30);
            lblSubtitle.TextAlign = ContentAlignment.MiddleCenter;
            this.Controls.Add(lblSubtitle);

            progressBar.Location = new Point(150, 275);
            progressBar.Size = new Size(460, 28);
            progressBar.Style = ProgressBarStyle.Continuous;
            progressBar.Maximum = 100;
            this.Controls.Add(progressBar);

            lblPercent.Text = "%0";
            lblPercent.Font = new Font("Arial", 11, FontStyle.Bold);
            lblPercent.ForeColor = Color.White;
            lblPercent.Location = new Point(330, 315);
            lblPercent.Size = new Size(100, 30);
            lblPercent.TextAlign = ContentAlignment.MiddleCenter;
            this.Controls.Add(lblPercent);

            timer.Interval = 35;
            timer.Tick += Timer_Tick;
            timer.Start();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            progressValue++;

            progressBar.Value = progressValue;
            lblPercent.Text = "%" + progressValue.ToString();

            if (progressValue == 30)
                lblSubtitle.Text = "Veritabanı bağlantısı hazırlanıyor...";

            if (progressValue == 60)
                lblSubtitle.Text = "Arayüz bileşenleri yükleniyor...";

            if (progressValue == 85)
                lblSubtitle.Text = "Sistem açılıyor...";

            if (progressValue >= 100)
            {
                timer.Stop();

                Form1 login = new Form1();
                login.Show();

                this.Hide();
            }
        }
    }
}