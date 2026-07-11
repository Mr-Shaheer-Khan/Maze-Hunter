using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace MazeHunter.UI
{
    public partial class MainMenuForm : Form
    {
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblHighScore;
        private System.Windows.Forms.Label lblHint;
        private Panel bgPanel;

        private bool _isFullScreen = false;

        private const int BASE_W = 560;
        private const int BASE_H = 640;

        public MainMenuForm()
        {
            InitializeComponent();
            InitializeForm();
        }

        private void InitializeForm()
        {
            this.Text = "Maze Hunter - Main Menu  [F11 = Fullscreen]";
            this.Size = new Size(BASE_W, BASE_H);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(5, 5, 20);
            this.FormBorderStyle = FormBorderStyle.Sizable;
            this.MaximizeBox = true;
            this.MinimumSize = new Size(400, 480);
            this.DoubleBuffered = true;
            this.KeyPreview = true;

            this.KeyDown += MainMenuForm_KeyDown;
            this.Resize += MainMenuForm_Resize;

            BuildControls();
        }

        // Rebuilds everything proportionally after fullscreen
        private void BuildControls()
        {
            this.Controls.Clear();

            int W = this.ClientSize.Width;
            int H = this.ClientSize.Height;

            int sceneH = (int)(H * 0.32);

            int maxFontByWidth = (int)(W / (11 * 0.67));
            int maxFontByHeight = (int)(H * 0.10);
            int titleFontSize = Math.Max(16, Math.Min(maxFontByWidth, maxFontByHeight));
            int titleH = (int)(titleFontSize * 2.0);

            int titleY = sceneH + (int)(H * 0.015);
            int lineY = titleY + titleH + 2;
            int lineW = (int)(W * 0.60);

            int hsH = (int)(H * 0.048);
            int hsFontSize = Math.Max(9, (int)(W * 0.020));
            int hsY = lineY + 5;

            int btnW = Math.Min((int)(W * 0.70), 580);
            int btnH = (int)(H * 0.080);
            int btnX = (W - btnW) / 2;
            int btnFontSize = Math.Max(10, (int)(W * 0.024));
            int gap = (int)(H * 0.018);
            int btn1Y = hsY + hsH + gap;
            int btn2Y = btn1Y + btnH + (int)(H * 0.016);

            int hintFontSize = Math.Max(7, (int)(W * 0.013));
            int hintH = (int)(H * 0.04);
            int hintY = H - hintH - (int)(H * 0.03);

            int blineY = H - (int)(H * 0.018) - 2;

            bgPanel = new Panel();
            bgPanel.Location = new Point(0, 0);
            bgPanel.Size = new Size(W, sceneH);
            bgPanel.BackColor = Color.Transparent;
            bgPanel.Paint += BgPanel_Paint;
            this.Controls.Add(bgPanel);

            // Title
            lblTitle = new System.Windows.Forms.Label();
            lblTitle.Text = "MAZE HUNTER";
            lblTitle.Font = new Font("Impact", titleFontSize, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(0, 230, 255);
            lblTitle.BackColor = Color.Transparent;
            lblTitle.AutoSize = false;
            lblTitle.Size = new Size(W, titleH);
            lblTitle.Location = new Point(0, titleY);
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            this.Controls.Add(lblTitle);

            Panel titleLine = new Panel();
            titleLine.Size = new Size(lineW, 2);
            titleLine.Location = new Point((W - lineW) / 2, lineY);
            titleLine.BackColor = Color.FromArgb(0, 200, 255);
            this.Controls.Add(titleLine);

            // High Score
            MazeHunter.DL.GameRepository repo = new MazeHunter.DL.GameRepository();
            lblHighScore = new System.Windows.Forms.Label();
            lblHighScore.Text = "★  High Score: " + repo.LoadHighScore() + "  ★";
            lblHighScore.Font = new Font("Arial", hsFontSize, FontStyle.Bold);
            lblHighScore.ForeColor = Color.Gold;
            lblHighScore.BackColor = Color.Transparent;
            lblHighScore.AutoSize = false;
            lblHighScore.Size = new Size(W, hsH);
            lblHighScore.Location = new Point(0, hsY);
            lblHighScore.TextAlign = ContentAlignment.MiddleCenter;
            this.Controls.Add(lblHighScore);

            // Start Button
            btnStart = new System.Windows.Forms.Button();
            btnStart.Text = "▶   START GAME";
            btnStart.Font = new Font("Arial", btnFontSize, FontStyle.Bold);
            btnStart.Size = new Size(btnW, btnH);
            btnStart.Location = new Point(btnX, btn1Y);
            btnStart.BackColor = Color.FromArgb(0, 130, 60);
            btnStart.ForeColor = Color.White;
            btnStart.FlatStyle = FlatStyle.Flat;
            btnStart.FlatAppearance.BorderColor = Color.FromArgb(0, 220, 100);
            btnStart.FlatAppearance.BorderSize = 2;
            btnStart.Cursor = Cursors.Hand;
            btnStart.Click += BtnStart_Click;
            this.Controls.Add(btnStart);

            // Exit Button
            btnExit = new System.Windows.Forms.Button();
            btnExit.Text = "✕   EXIT";
            btnExit.Font = new Font("Arial", btnFontSize, FontStyle.Bold);
            btnExit.Size = new Size(btnW, btnH);
            btnExit.Location = new Point(btnX, btn2Y);
            btnExit.BackColor = Color.FromArgb(130, 20, 20);
            btnExit.ForeColor = Color.White;
            btnExit.FlatStyle = FlatStyle.Flat;
            btnExit.FlatAppearance.BorderColor = Color.FromArgb(220, 50, 50);
            btnExit.FlatAppearance.BorderSize = 2;
            btnExit.Cursor = Cursors.Hand;
            btnExit.Click += BtnExit_Click;
            this.Controls.Add(btnExit);

            // Fullscreen Button
            System.Windows.Forms.Button btnFS = new System.Windows.Forms.Button();
            btnFS.Text = "⛶  F11";
            btnFS.Font = new Font("Arial", 8, FontStyle.Bold);
            btnFS.Size = new Size(72, 26);
            btnFS.Location = new Point(W - 78, 6);
            btnFS.BackColor = Color.FromArgb(30, 30, 70);
            btnFS.ForeColor = Color.Cyan;
            btnFS.FlatStyle = FlatStyle.Flat;
            btnFS.FlatAppearance.BorderColor = Color.FromArgb(0, 160, 220);
            btnFS.FlatAppearance.BorderSize = 1;
            btnFS.Cursor = Cursors.Hand;
            btnFS.Click += (s, ev) => ToggleFullscreen();
            this.Controls.Add(btnFS);
            btnFS.BringToFront();

            // Hint label
            lblHint = new System.Windows.Forms.Label();
            lblHint.Text = "WASD: Move  |  Space: Shoot  |  Reach GREEN EXIT to Win  |  F11: Fullscreen";
            lblHint.Font = new Font("Arial", hintFontSize);
            lblHint.ForeColor = Color.FromArgb(100, 100, 130);
            lblHint.BackColor = Color.Transparent;
            lblHint.AutoSize = false;
            lblHint.Size = new Size(W - 20, hintH);
            lblHint.Location = new Point(10, hintY);
            lblHint.TextAlign = ContentAlignment.MiddleCenter;
            this.Controls.Add(lblHint);

            Panel bottomLine = new Panel();
            bottomLine.Size = new Size(W - 10, 2);
            bottomLine.Location = new Point(5, blineY);
            bottomLine.BackColor = Color.FromArgb(180, 0, 255);
            this.Controls.Add(bottomLine);
        }

        private void ToggleFullscreen()
        {
            if (!_isFullScreen)
            {
                this.FormBorderStyle = FormBorderStyle.None;
                this.WindowState = FormWindowState.Maximized;
                _isFullScreen = true;
            }
            else
            {
                this.FormBorderStyle = FormBorderStyle.Sizable;
                this.WindowState = FormWindowState.Normal;
                this.Size = new Size(BASE_W, BASE_H);
                _isFullScreen = false;
            }
        }

        private void MainMenuForm_Resize(object sender, EventArgs e)
        {
            if (this.ClientSize.Width < 100 || this.ClientSize.Height < 100) return;
            BuildControls();
        }

        private void MainMenuForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F11) ToggleFullscreen();
        }

        // Background Scene
        private void BgPanel_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            int W = bgPanel.Width;
            int H = bgPanel.Height;
            if (W < 2 || H < 2) return;

            // Sky
            using (LinearGradientBrush sky = new LinearGradientBrush(
                new Rectangle(0, 0, W, H),
                Color.FromArgb(5, 5, 30),
                Color.FromArgb(18, 10, 45),
                LinearGradientMode.Vertical))
            { g.FillRectangle(sky, 0, 0, W, H); }

            // Buildings
            int[][] bldg = {
                new int[]{ 0,           (int)(H*.18), (int)(W*.08), H },
                new int[]{ (int)(W*.07),(int)(H*.08), (int)(W*.07), H },
                new int[]{ (int)(W*.13),(int)(H*.03), (int)(W*.10), H },
                new int[]{ (int)(W*.22),(int)(H*.14), (int)(W*.05), H },
                new int[]{ (int)(W*.70),(int)(H*.10), (int)(W*.09), H },
                new int[]{ (int)(W*.78),(int)(H*.18), (int)(W*.06), H },
                new int[]{ (int)(W*.83),(int)(H*.02), (int)(W*.09), H },
                new int[]{ (int)(W*.91),(int)(H*.16), (int)(W*.09), H },
            };
            Random rng = new Random(7);
            int winW = Math.Max(3, (int)(W * .007));
            int winH = Math.Max(2, (int)(H * .045));
            int winGapX = Math.Max(6, (int)(W * .012));
            int winGapY = Math.Max(6, (int)(H * .07));

            foreach (var b in bldg)
            {
                Color bc = Color.FromArgb(
                    rng.Next(10, 22), rng.Next(10, 20), rng.Next(38, 58));
                g.FillRectangle(new SolidBrush(bc), b[0], b[1], b[2], b[3]);
                using (Pen top = new Pen(Color.FromArgb(55, 0, 180, 255), 1))
                    g.DrawLine(top, b[0], b[1], b[0] + b[2], b[1]);

                int groundY2 = (int)(H * 0.72);
                for (int wy = b[1] + 5; wy < groundY2 - winH; wy += winGapY)
                    for (int wx = b[0] + 3; wx < b[0] + b[2] - winW - 2; wx += winGapX)
                    {
                        int alpha = rng.Next(3) == 0
                            ? rng.Next(100, 200) : rng.Next(15, 55);
                        Color wc = rng.Next(2) == 0
                            ? Color.FromArgb(alpha, 0, 200, 255)
                            : Color.FromArgb(alpha, 200, 0, 255);
                        g.FillRectangle(new SolidBrush(wc), wx, wy, winW, winH);
                    }
            }

            // Ground
            int groundY = (int)(H * 0.70);
            using (LinearGradientBrush floor = new LinearGradientBrush(
                new Rectangle(0, groundY, W, H - groundY + 1),
                Color.FromArgb(12, 8, 35),
                Color.FromArgb(5, 5, 20),
                LinearGradientMode.Vertical))
            { g.FillRectangle(floor, 0, groundY, W, H - groundY + 1); }

            int vanishX = W / 2;
            using (Pen mp = new Pen(Color.FromArgb(70, 180, 0, 220), 1))
            {
                int gridRows = 5;
                for (int row = 1; row <= gridRows; row++)
                {
                    int ly = groundY + row * (H - groundY) / (gridRows + 1);
                    g.DrawLine(mp, (int)(W * .08), ly, (int)(W * .92), ly);
                }
                for (int col = 0; col <= 16; col++)
                {
                    int bx = (int)(W * .08) + col * (int)(W * .84 / 16);
                    g.DrawLine(mp, vanishX, groundY, bx, H);
                }
            }
            using (Pen np = new Pen(Color.FromArgb(140, 255, 0, 160), 2))
            {
                int y1 = groundY + (H - groundY) * 2 / 5;
                int y2 = groundY + (H - groundY) * 4 / 5;
                g.DrawLine(np, (int)(W * .10), y1, (int)(W * .90), y1);
                g.DrawLine(np, (int)(W * .13), y2, (int)(W * .87), y2);
            }

            // Soldier
            DrawSoldier(g, W / 2, (int)(H * 0.25), H);

            int soldierFeet = (int)(H * 0.25) + (int)(H * 0.52);
            int gw = (int)(W * 0.14), gh = Math.Max(6, (int)(H * 0.055));
            using (GraphicsPath gp = new GraphicsPath())
            {
                gp.AddEllipse(W / 2 - gw / 2, soldierFeet - gh / 2, gw, gh);
                using (PathGradientBrush pgb = new PathGradientBrush(gp))
                {
                    pgb.CenterColor = Color.FromArgb(100, 180, 0, 255);
                    pgb.SurroundColors = new Color[] { Color.Transparent };
                    g.FillEllipse(pgb, W / 2 - gw / 2, soldierFeet - gh / 2, gw, gh);
                }
            }

            // Panel border
            using (Pen border = new Pen(Color.FromArgb(70, 0, 180, 255), 2))
                g.DrawRectangle(border, 1, 1, W - 3, H - 3);
        }

        private void DrawSoldier(Graphics g, int cx, int baseY, int panelH)
        {
            // Soldier scales
            float scale = Math.Max(0.5f, panelH / 260f);
            int sh = (int)(80 * scale);
            int bw = (int)(24 * scale);
            int bh = (int)(28 * scale);
            int lw = (int)(9 * scale);
            int lh = (int)(26 * scale);
            int hr = (int)(9 * scale);
            int aw = (int)(7 * scale);
            int gunW = (int)(22 * scale);
            int gunH = Math.Max(3, (int)(5 * scale));
            int bootH = Math.Max(2, (int)(5 * scale));

            Color coat = Color.FromArgb(20, 20, 42);
            Color skin = Color.FromArgb(170, 130, 100);
            Color dark = Color.FromArgb(10, 10, 25);

            int headTop = baseY;
            int bodyTop = headTop + hr * 2 + 2;
            int legTop = bodyTop + bh;
            int bootTop = legTop + lh;

            g.FillRectangle(new SolidBrush(dark), cx - lw - 1, legTop, lw, lh);
            g.FillRectangle(new SolidBrush(dark), cx + 1, legTop, lw, lh);
            g.FillRectangle(new SolidBrush(Color.FromArgb(8, 8, 18)),
                cx - lw - 2, bootTop, lw + 2, bootH);
            g.FillRectangle(new SolidBrush(Color.FromArgb(8, 8, 18)),
                cx, bootTop, lw + 2, bootH);
            g.FillRectangle(new SolidBrush(coat), cx - lw - 1, legTop, lw, lh / 2);
            g.FillRectangle(new SolidBrush(coat), cx + 1, legTop, lw, lh / 2);
            g.FillRectangle(new SolidBrush(coat), cx - bw / 2, bodyTop, bw, bh);
            g.FillRectangle(new SolidBrush(coat), cx - bw / 2 - aw - 1, bodyTop + 2, aw, bh);
            g.FillRectangle(new SolidBrush(coat), cx + bw / 2 + 1, bodyTop + 2, aw, bh);
            g.FillEllipse(new SolidBrush(skin), cx - hr, headTop, hr * 2, (int)(hr * 1.9));
            g.FillRectangle(new SolidBrush(dark), cx - hr - 1, headTop - 2, hr * 2 + 2, hr);
            using (Pen vp = new Pen(Color.FromArgb(160, 0, 200, 255), 1))
                g.DrawLine(vp, cx - hr + 2, headTop + hr / 2,
                               cx + hr - 2, headTop + hr / 2);
            g.FillRectangle(new SolidBrush(Color.FromArgb(30, 30, 60)),
                cx + bw / 2 + aw, bodyTop + bh / 3, gunW, gunH);
            g.FillRectangle(new SolidBrush(Color.DimGray),
                cx + bw / 2 + aw, bodyTop + bh / 3 - 2, gunW / 2, gunH + 4);
            using (Pen glow = new Pen(Color.FromArgb(160, 0, 210, 255), 1))
                g.DrawRectangle(glow,
                    cx + bw / 2 + aw, bodyTop + bh / 3, gunW, gunH);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            using (Pen p = new Pen(Color.FromArgb(0, 180, 255), 2))
                e.Graphics.DrawRectangle(p, 1, 1, this.Width - 3, this.Height - 3);
        }

        private void BtnStart_Click(object sender, EventArgs e)
        {
            bool wasFullscreen = _isFullScreen;
            GameForm game = new GameForm();
            game.FormClosed += (s, ev) =>
            {
                // Refresh high score
                MazeHunter.DL.GameRepository repo = new MazeHunter.DL.GameRepository();
                BuildControls();
                this.Show();
                if (wasFullscreen && !_isFullScreen) ToggleFullscreen();
            };
            this.Hide();
            if (wasFullscreen) game.ToggleFullscreen();
            game.Show();
        }

        private void BtnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
