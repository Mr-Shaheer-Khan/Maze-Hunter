using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace MazeHunter.UI
{
    public partial class SplashScreenForm : Form
    {
        private System.Windows.Forms.ProgressBar progressBar;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblLoading;
        private System.Windows.Forms.Timer timerLoad;
        private int _progress = 0;

        public SplashScreenForm()
        {
            InitializeComponent();
            InitializeForm();
        }

        private void InitializeForm()
        {
            this.Text = "Maze Hunter";
            this.Size = new Size(700, 500);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.None;
            this.BackColor = Color.FromArgb(5, 5, 20);
            this.DoubleBuffered = true;

            // Title Label
            lblTitle = new System.Windows.Forms.Label();
            lblTitle.Text = "MAZE HUNTER";
            lblTitle.Font = new Font("Impact", 52, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(0, 230, 255);
            lblTitle.BackColor = Color.Transparent;
            lblTitle.AutoSize = false;
            lblTitle.Size = new Size(660, 85);
            lblTitle.Location = new Point(20, 30);
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            this.Controls.Add(lblTitle);

            // Subtitle
            System.Windows.Forms.Label lblSub = new System.Windows.Forms.Label();
            lblSub.Text = "OOP Final Project  ·  UET Lahore  ·  Department of Computer Science";
            lblSub.Font = new Font("Arial", 9, FontStyle.Italic);
            lblSub.ForeColor = Color.FromArgb(160, 160, 210);
            lblSub.BackColor = Color.Transparent;
            lblSub.AutoSize = false;
            lblSub.Size = new Size(660, 25);
            lblSub.Location = new Point(20, 118);
            lblSub.TextAlign = ContentAlignment.MiddleCenter;
            this.Controls.Add(lblSub);

            // Flavour text
            System.Windows.Forms.Label lblFlavour = new System.Windows.Forms.Label();
            lblFlavour.Text = "\"Hunt or be hunted. The maze never sleeps.\"";
            lblFlavour.Font = new Font("Arial", 10, FontStyle.Italic);
            lblFlavour.ForeColor = Color.FromArgb(200, 80, 255);
            lblFlavour.BackColor = Color.Transparent;
            lblFlavour.AutoSize = false;
            lblFlavour.Size = new Size(660, 25);
            lblFlavour.Location = new Point(20, 148);
            lblFlavour.TextAlign = ContentAlignment.MiddleCenter;
            this.Controls.Add(lblFlavour);

            // Cyberpunk scene panel
            Panel scenePanel = new Panel();
            scenePanel.Size = new Size(660, 200);
            scenePanel.Location = new Point(20, 185);
            scenePanel.BackColor = Color.Transparent;
            scenePanel.Paint += ScenePanel_Paint;
            this.Controls.Add(scenePanel);

            // Loading label
            lblLoading = new System.Windows.Forms.Label();
            lblLoading.Text = "Initializing...";
            lblLoading.Font = new Font("Consolas", 10);
            lblLoading.ForeColor = Color.FromArgb(0, 200, 100);
            lblLoading.BackColor = Color.Transparent;
            lblLoading.AutoSize = false;
            lblLoading.Size = new Size(660, 22);
            lblLoading.Location = new Point(20, 398);
            lblLoading.TextAlign = ContentAlignment.MiddleCenter;
            this.Controls.Add(lblLoading);

            // Progress bar
            progressBar = new System.Windows.Forms.ProgressBar();
            progressBar.Size = new Size(600, 18);
            progressBar.Location = new Point(50, 424);
            progressBar.Minimum = 0;
            progressBar.Maximum = 100;
            progressBar.Value = 0;
            progressBar.Style = ProgressBarStyle.Continuous;
            this.Controls.Add(progressBar);

            // Version label
            System.Windows.Forms.Label lblVer = new System.Windows.Forms.Label();
            lblVer.Text = "v1.0";
            lblVer.Font = new Font("Arial", 7);
            lblVer.ForeColor = Color.FromArgb(80, 80, 100);
            lblVer.BackColor = Color.Transparent;
            lblVer.AutoSize = false;
            lblVer.Size = new Size(660, 18);
            lblVer.Location = new Point(20, 456);
            lblVer.TextAlign = ContentAlignment.MiddleRight;
            this.Controls.Add(lblVer);

            // Timer
            timerLoad = new System.Windows.Forms.Timer();
            timerLoad.Interval = 25;
            timerLoad.Tick += TimerLoad_Tick;
            timerLoad.Start();
        }

        // Cyberpunk scene
        private void ScenePanel_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            int W = 660, H = 200;

            // Sky gradient
            using (LinearGradientBrush sky = new LinearGradientBrush(
                new Rectangle(0, 0, W, H),
                Color.FromArgb(5, 5, 25),
                Color.FromArgb(15, 10, 40),
                LinearGradientMode.Vertical))
            { g.FillRectangle(sky, 0, 0, W, H); }

            // Distant city buildings
            DrawBuilding(g, 0, 80, 40, 120, Color.FromArgb(15, 15, 45));
            DrawBuilding(g, 35, 60, 30, 140, Color.FromArgb(18, 18, 50));
            DrawBuilding(g, 60, 50, 50, 150, Color.FromArgb(12, 12, 40));
            DrawBuilding(g, 105, 40, 35, 160, Color.FromArgb(20, 15, 55));
            DrawBuilding(g, 135, 70, 25, 130, Color.FromArgb(15, 15, 45));
            DrawBuilding(g, 580, 45, 40, 155, Color.FromArgb(18, 12, 50));
            DrawBuilding(g, 615, 55, 30, 145, Color.FromArgb(15, 15, 45));
            DrawBuilding(g, 640, 35, 60, 165, Color.FromArgb(20, 18, 55));

            Random rng = new Random(42);
            int[][] buildingDefs = new int[][] {
                new int[]{0,80,40}, new int[]{35,60,30}, new int[]{60,50,50},
                new int[]{580,45,40}, new int[]{615,55,30}, new int[]{640,35,60}
            };
            foreach (var bd in buildingDefs)
            {
                int bx = bd[0], by = bd[1], bw = bd[2];
                for (int wy = by + 5; wy < H - 20; wy += 10)
                    for (int wx = bx + 3; wx < bx + bw - 5; wx += 8)
                    {
                        Color wc = rng.Next(3) == 0
                            ? Color.FromArgb(rng.Next(100, 200), 0, 200, 255)
                            : rng.Next(2) == 0
                                ? Color.FromArgb(rng.Next(80, 160), 180, 0, 255)
                                : Color.FromArgb(20, 255, 255, 255);
                        g.FillRectangle(new SolidBrush(wc), wx, wy, 4, 3);
                    }
            }

            // Ground
            using (LinearGradientBrush floor = new LinearGradientBrush(
                new Rectangle(0, 155, W, 45),
                Color.FromArgb(10, 10, 30),
                Color.FromArgb(5, 5, 20),
                LinearGradientMode.Vertical))
            { g.FillRectangle(floor, 0, 155, W, 45); }

            // Maze grid on ground
            Pen mazePen = new Pen(Color.FromArgb(120, 180, 0, 255), 1);
            for (int row = 0; row < 5; row++)
            {
                int y = 160 + row * 8;
                g.DrawLine(mazePen, 100, y, W - 100, y);
            }
            for (int col = 0; col <= 12; col++)
            {
                int baseX = 100 + col * (460 / 12);
                g.DrawLine(mazePen, 330, 158, baseX, 200);
            }
            mazePen.Dispose();

            Pen neonPink = new Pen(Color.FromArgb(160, 255, 0, 150), 2);
            g.DrawLine(neonPink, 150, 175, 510, 175);
            g.DrawLine(neonPink, 180, 185, 480, 185);
            neonPink.Dispose();

            DrawSoldier(g, 305, 115);

            using (GraphicsPath gp = new GraphicsPath())
            {
                gp.AddEllipse(285, 170, 80, 15);
                using (PathGradientBrush pgb = new PathGradientBrush(gp))
                {
                    pgb.CenterColor = Color.FromArgb(100, 180, 0, 255);
                    pgb.SurroundColors = new Color[] { Color.Transparent };
                    g.FillEllipse(pgb, 285, 170, 80, 15);
                }
            }

            Pen gunGlow = new Pen(Color.FromArgb(180, 0, 220, 255), 3);
            g.DrawLine(gunGlow, 330, 148, 360, 155);
            gunGlow.Dispose();
        }

        private void DrawBuilding(Graphics g, int x, int y, int w, int h, Color c)
        {
            g.FillRectangle(new SolidBrush(c), x, y, w, h);
        }

        private void DrawSoldier(Graphics g, int cx, int baseY)
        {
            Color coat = Color.FromArgb(25, 25, 45);
            Color skin = Color.FromArgb(180, 140, 110);
            Color dark = Color.FromArgb(15, 15, 30);

            g.FillRectangle(new SolidBrush(dark), cx - 8, baseY + 32, 7, 28);
            g.FillRectangle(new SolidBrush(dark), cx + 1, baseY + 32, 7, 28);
            g.FillRectangle(new SolidBrush(Color.FromArgb(10, 10, 20)), cx - 9, baseY + 56, 9, 6);
            g.FillRectangle(new SolidBrush(Color.FromArgb(10, 10, 20)), cx, baseY + 56, 9, 6);
            g.FillRectangle(new SolidBrush(coat), cx - 12, baseY + 10, 24, 28);
            g.FillRectangle(new SolidBrush(coat), cx - 18, baseY + 12, 7, 20);
            g.FillRectangle(new SolidBrush(coat), cx + 11, baseY + 12, 7, 18);
            g.FillEllipse(new SolidBrush(skin), cx - 7, baseY, 14, 13);
            g.FillRectangle(new SolidBrush(dark), cx - 8, baseY - 2, 16, 6);
            g.FillRectangle(new SolidBrush(Color.FromArgb(0, 180, 220)), cx + 10, baseY + 20, 22, 4);
            g.FillRectangle(new SolidBrush(Color.DimGray), cx + 10, baseY + 18, 10, 8);
        }

        // Loading
        private void TimerLoad_Tick(object sender, EventArgs e)
        {
            _progress += 1;
            if (_progress > 100) _progress = 100;

            progressBar.Value = _progress;

            if (_progress < 30)
                lblLoading.Text = "Loading assets...  " + _progress + "%";
            else if (_progress < 60)
                lblLoading.Text = "Building maze...   " + _progress + "%";
            else if (_progress < 85)
                lblLoading.Text = "Spawning enemies... " + _progress + "%";
            else
                lblLoading.Text = "Ready!             " + _progress + "%";

            if (_progress >= 100)
            {
                timerLoad.Stop();
                MainMenuForm menu = new MainMenuForm();
                menu.FormClosed += (s, ev) => Application.Exit();
                menu.Show();
                this.Hide();
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            // Neon border
            using (Pen p = new Pen(Color.FromArgb(0, 180, 255), 3))
                e.Graphics.DrawRectangle(p, 2, 2, this.Width - 5, this.Height - 5);
            using (Pen p2 = new Pen(Color.FromArgb(60, 0, 180, 255), 8))
                e.Graphics.DrawRectangle(p2, 5, 5, this.Width - 11, this.Height - 11);
        }
    }
}
