using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using MazeHunter.BL;
using MazeHunter.Models;
using MazeHunter.Utilities;

namespace MazeHunter.UI
{
    public partial class GameForm : Form
    {
        private GameManager _gameManager;
        private System.Windows.Forms.Timer _gameTimer;

        private PictureBox _pbPlayer;
        private System.Windows.Forms.Label _lblLives;
        private System.Windows.Forms.Label _lblScore;
        private System.Windows.Forms.Label _lblMessage;

        private List<Panel> _walls = new List<Panel>();
        private Panel _exitTile;
        private List<PictureBox> _bulletPictures = new List<PictureBox>();

        // WASD key states
        private bool _keyW, _keyS, _keyA, _keyD, _keySpace;
        private bool _spacePressedLastFrame = false;

        private int _score = 0;

        private float _scaleX = 1f;
        private float _scaleY = 1f;
        private bool _isFullScreen = false;

        private int _currentTileSize = Constants.TileSize;

        private int[,] _mazeGrid = new int[,]
        {
            {1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1},
            {1,0,0,0,0,0,1,0,0,0,0,0,0,0,1,0,0,0,0,1},
            {1,0,1,1,0,0,1,0,1,1,1,1,0,0,1,0,1,1,0,1},
            {1,0,1,0,0,0,0,0,0,0,0,0,0,0,0,0,0,1,0,1},
            {1,0,1,0,1,1,1,0,1,1,1,1,0,1,1,1,0,1,0,1},
            {1,0,0,0,0,0,0,0,0,2,0,0,0,0,0,0,0,0,0,1},
            {1,0,1,1,1,0,1,1,1,1,1,1,1,0,1,1,1,1,0,1},
            {1,0,1,0,0,0,0,0,0,0,0,0,0,0,0,0,0,1,0,1},
            {1,0,1,0,1,1,0,1,1,0,1,1,0,1,1,0,0,1,0,1},
            {1,0,0,0,1,0,0,0,0,0,0,0,0,0,0,0,0,0,0,1},
            {1,1,1,0,1,0,1,1,0,1,1,0,1,1,0,1,0,1,1,1},
            {1,0,0,0,0,0,1,2,0,0,0,0,0,1,0,0,0,0,0,1},
            {1,0,1,1,1,0,1,0,1,1,1,1,0,1,0,1,1,1,0,1},
            {1,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,1},
            {1,0,1,0,1,1,1,1,0,1,1,0,1,1,1,1,0,1,0,1},
            {1,0,1,0,0,0,0,0,0,0,0,0,0,0,0,0,0,1,0,1},
            {1,0,1,1,1,0,1,1,1,0,1,1,1,0,1,1,1,1,0,1},
            {1,9,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,1},
            {1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1}
        };

        public GameForm()
        {
            InitializeComponent();
            InitializeForm();
            SetupGame();
        }

        private void InitializeForm()
        {
            this.Text = "Maze Hunter - Game  [F11 = Fullscreen]";
            this.ClientSize = new Size(
                Constants.TileSize * Constants.MazeCols,
                Constants.TileSize * Constants.MazeRows + Constants.HudHeight);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(10, 10, 25);
            this.FormBorderStyle = FormBorderStyle.Sizable;
            this.MaximizeBox = true;
            this.KeyPreview = true;
            this.DoubleBuffered = true;

            this.KeyDown += GameForm_KeyDown;
            this.KeyUp += GameForm_KeyUp;
            this.Resize += GameForm_Resize;
        }

        // Game Setup
        private void SetupGame()
        {
            _currentTileSize = Constants.TileSize;
            _gameManager = new GameManager();
            _score = 0;

            BuildMaze(_currentTileSize);
            SetupPlayer(_currentTileSize);
            SetupEnemies(_currentTileSize);
            SetupUI();

            _gameTimer = new System.Windows.Forms.Timer();
            _gameTimer.Interval = Constants.GameTimerInterval;
            _gameTimer.Tick += GameTimer_Tick;
            _gameTimer.Start();

            _gameManager.InitializeServices();
        }

        // Fullscreen
        public void ToggleFullscreen()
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
                this.ClientSize = new Size(
                    Constants.TileSize * Constants.MazeCols,
                    Constants.TileSize * Constants.MazeRows + Constants.HudHeight);
                _isFullScreen = false;
            }
        }

        // Rebuilds everything scaled to new window size (after fullscreen)
        private void GameForm_Resize(object sender, EventArgs e)
        {
            if (_gameTimer == null) return;

            int availW = this.ClientSize.Width;
            int availH = this.ClientSize.Height - Constants.HudHeight;

            int tileByCols = availW / Constants.MazeCols;
            int tileByRows = availH / Constants.MazeRows;
            int newTile = Math.Max(10, Math.Min(tileByCols, tileByRows));

            if (newTile == _currentTileSize) return;

            _currentTileSize = newTile;
            RebuildGameAtCurrentScale();
        }

        private void RebuildGameAtCurrentScale()
        {
            bool wasRunning = _gameTimer.Enabled;
            _gameTimer.Stop();

            this.Controls.Clear();
            _walls.Clear();
            _bulletPictures.Clear();

            _gameManager.Player.X = _gameManager.Player.TileCol * _currentTileSize;
            _gameManager.Player.Y = _gameManager.Player.TileRow * _currentTileSize + Constants.HudHeight;

            // Rebuilds maze
            RebuildMazeVisuals(_currentTileSize);

            // Rebuilds player picture
            _pbPlayer = new PictureBox();
            _pbPlayer.Size = new Size(_currentTileSize - 4, _currentTileSize - 4);
            _pbPlayer.Location = new Point(
                _gameManager.Player.X + 2,
                _gameManager.Player.Y + 2);
            _pbPlayer.BackColor = Color.Transparent;
            _pbPlayer.Image = CreatePlayerBitmap(_currentTileSize);
            _pbPlayer.SizeMode = PictureBoxSizeMode.StretchImage;
            _gameManager.Player.Picture = _pbPlayer;
            this.Controls.Add(_pbPlayer);

            // Rebuild enemy pictures
            foreach (Enemy en in _gameManager.Enemies)
            {
                en.X = en.TileCol * _currentTileSize;
                en.Y = en.TileRow * _currentTileSize + Constants.HudHeight;
                en.PatrolMin = en.PatrolMinTile * _currentTileSize;
                en.PatrolMax = en.PatrolMaxTile * _currentTileSize;

                PictureBox pb = CreateEnemyPictureBox(en.X, en.Y, en.BodyColor, _currentTileSize);
                en.Picture = pb;
                this.Controls.Add(pb);
                pb.BringToFront();
            }

            // Rebuild heal items
            foreach (HealItem h in _gameManager.HealItems)
            {
                if (!h.IsAlive) continue;
                h.X = h.TileCol * _currentTileSize;
                h.Y = h.TileRow * _currentTileSize + Constants.HudHeight;
                PictureBox pbH = CreateHealPictureBox(h.X, h.Y, _currentTileSize);
                h.Picture = pbH;
                this.Controls.Add(pbH);
            }

            // Clears bullets
            _gameManager.Bullets.Clear();

            SetupUI();

            if (wasRunning) _gameTimer.Start();
        }

        // Buildss Maze
        private void BuildMaze(int tileSize)
        {
            int rows = _mazeGrid.GetLength(0);
            int cols = _mazeGrid.GetLength(1);
            int offsetY = Constants.HudHeight;
            _exitTile = null;

            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < cols; c++)
                {
                    int val = _mazeGrid[r, c];
                    int px = c * tileSize;
                    int py = r * tileSize + offsetY;

                    if (val == 1)
                    {
                        Panel wall = new Panel();
                        wall.Location = new Point(px, py);
                        wall.Size = new Size(tileSize, tileSize);
                        wall.BackColor = Color.FromArgb(20, 60, 160);
                        wall.BorderStyle = BorderStyle.FixedSingle;
                        this.Controls.Add(wall);
                        _walls.Add(wall);
                    }
                    else if (val == 2)
                    {
                        HealItem hi = new HealItem(px, py);
                        hi.TileCol = c;
                        hi.TileRow = r;
                        PictureBox pbHeal = CreateHealPictureBox(px, py, tileSize);
                        hi.Picture = pbHeal;
                        this.Controls.Add(pbHeal);
                        _gameManager.AddHealItem(hi);
                    }
                    else if (val == 9)
                    {
                        _exitTile = new Panel();
                        _exitTile.Location = new Point(px, py);
                        _exitTile.Size = new Size(tileSize, tileSize);
                        _exitTile.BackColor = Color.LimeGreen;
                        _exitTile.BorderStyle = BorderStyle.FixedSingle;
                        this.Controls.Add(_exitTile);

                        System.Windows.Forms.Label lbl = new System.Windows.Forms.Label();
                        lbl.Text = "EXIT";
                        lbl.Font = new Font("Arial", Math.Max(5, tileSize / 8), FontStyle.Bold);
                        lbl.ForeColor = Color.Black;
                        lbl.Size = new Size(tileSize - 2, tileSize / 2);
                        lbl.Location = new Point(1, tileSize / 4);
                        lbl.TextAlign = ContentAlignment.MiddleCenter;
                        _exitTile.Controls.Add(lbl);
                    }
                }
            }
        }

        // Rebuild maze visuals only from grid (used on resize)
        private void RebuildMazeVisuals(int tileSize)
        {
            _exitTile = null;
            int rows = _mazeGrid.GetLength(0);
            int cols = _mazeGrid.GetLength(1);
            int offsetY = Constants.HudHeight;

            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < cols; c++)
                {
                    int val = _mazeGrid[r, c];
                    int px = c * tileSize;
                    int py = r * tileSize + offsetY;

                    if (val == 1)
                    {
                        Panel wall = new Panel();
                        wall.Location = new Point(px, py);
                        wall.Size = new Size(tileSize, tileSize);
                        wall.BackColor = Color.FromArgb(20, 60, 160);
                        wall.BorderStyle = BorderStyle.FixedSingle;
                        this.Controls.Add(wall);
                        _walls.Add(wall);
                    }
                    else if (val == 9)
                    {
                        _exitTile = new Panel();
                        _exitTile.Location = new Point(px, py);
                        _exitTile.Size = new Size(tileSize, tileSize);
                        _exitTile.BackColor = Color.LimeGreen;
                        _exitTile.BorderStyle = BorderStyle.FixedSingle;
                        this.Controls.Add(_exitTile);

                        System.Windows.Forms.Label lbl = new System.Windows.Forms.Label();
                        lbl.Text = "EXIT";
                        lbl.Font = new Font("Arial", Math.Max(5, tileSize / 8), FontStyle.Bold);
                        lbl.ForeColor = Color.Black;
                        lbl.Size = new Size(tileSize - 2, tileSize / 2);
                        lbl.Location = new Point(1, tileSize / 4);
                        lbl.TextAlign = ContentAlignment.MiddleCenter;
                        _exitTile.Controls.Add(lbl);
                    }
                }
            }
        }

        private PictureBox CreateHealPictureBox(int x, int y, int tileSize)
        {
            PictureBox pb = new PictureBox();
            pb.Size = new Size(tileSize - 4, tileSize - 4);
            pb.Location = new Point(x + 2, y + 2);
            pb.BackColor = Color.Transparent;

            Bitmap bmp = new Bitmap(pb.Width, pb.Height);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.Transparent);
                g.FillRectangle(Brushes.White, 4, 4, pb.Width - 8, pb.Height - 8);
                using (Pen gp = new Pen(Color.LimeGreen, Math.Max(2, tileSize / 12)))
                {
                    int cx = pb.Width / 2, cy = pb.Height / 2;
                    g.DrawLine(gp, cx, 6, cx, pb.Height - 6);
                    g.DrawLine(gp, 6, cy, pb.Width - 6, cy);
                }
            }
            pb.Image = bmp;
            return pb;
        }

        // Player Setup
        private void SetupPlayer(int tileSize)
        {
            int startX = 1 * tileSize;
            int startY = 1 * tileSize + Constants.HudHeight;

            _gameManager.Player.X = startX;
            _gameManager.Player.Y = startY;
            _gameManager.Player.TileCol = 1;
            _gameManager.Player.TileRow = 1;

            _pbPlayer = new PictureBox();
            _pbPlayer.Size = new Size(tileSize - 4, tileSize - 4);
            _pbPlayer.Location = new Point(startX + 2, startY + 2);
            _pbPlayer.BackColor = Color.Transparent;
            _pbPlayer.Image = CreatePlayerBitmap(tileSize);
            _pbPlayer.SizeMode = PictureBoxSizeMode.StretchImage;

            _gameManager.Player.Picture = _pbPlayer;
            this.Controls.Add(_pbPlayer);
            _pbPlayer.BringToFront();
        }

        private Bitmap CreatePlayerBitmap(int tileSize)
        {
            int w = tileSize - 4, h = tileSize - 4;
            Bitmap bmp = new Bitmap(Math.Max(1, w), Math.Max(1, h));
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.Transparent);
                g.FillRectangle(Brushes.DarkSlateBlue, w / 4, h * 3 / 4, w / 5, h / 4);
                g.FillRectangle(Brushes.DarkSlateBlue, w * 9 / 20, h * 3 / 4, w / 5, h / 4);
                g.FillRectangle(Brushes.RoyalBlue, w / 4, h / 3, w / 2, h / 2);
                g.FillRectangle(Brushes.Gold, w / 2 - 3, h / 2, 6, 5);
                g.FillEllipse(Brushes.PeachPuff, w / 3, 2, w / 3, h / 4);
                g.FillRectangle(Brushes.DarkBlue, w / 3 - 2, 2, w / 3 + 4, 5);
                g.FillRectangle(Brushes.Black, w / 3 + 1, 6, 5, 3);
                g.FillRectangle(Brushes.Black, w * 4 / 9 + 1, 6, 5, 3);
                g.FillRectangle(Brushes.DarkGray, w * 3 / 4, h * 4 / 9, w / 5, h / 7);
            }
            return bmp;
        }

        // Enemy Setup
        private void SetupEnemies(int tileSize)
        {
            SpawnEnemy(1, 5, 1, 6, Color.OrangeRed, tileSize);
            SpawnEnemy(10, 9, 10, 17, Color.MediumOrchid, tileSize);
            SpawnEnemy(3, 13, 3, 8, Color.Tomato, tileSize);
        }

        private void SpawnEnemy(int col, int row, int pMinTile, int pMaxTile,
                                 Color color, int tileSize)
        {
            int ex = col * tileSize;
            int ey = row * tileSize + Constants.HudHeight;
            int mn = pMinTile * tileSize;
            int mx = pMaxTile * tileSize;

            Enemy enemy = new Enemy(ex, ey, mn, mx, true);
            enemy.TileCol = col;
            enemy.TileRow = row;
            enemy.PatrolMinTile = pMinTile;
            enemy.PatrolMaxTile = pMaxTile;
            enemy.BodyColor = color;

            PictureBox pb = CreateEnemyPictureBox(ex, ey, color, tileSize);
            enemy.Picture = pb;
            this.Controls.Add(pb);
            pb.BringToFront();
            _gameManager.AddEnemy(enemy);
        }

        private PictureBox CreateEnemyPictureBox(int x, int y, Color bodyColor, int tileSize)
        {
            PictureBox pb = new PictureBox();
            pb.Size = new Size(tileSize - 4, tileSize - 4);
            pb.Location = new Point(x + 2, y + 2);
            pb.BackColor = Color.Transparent;
            pb.Image = CreateEnemyBitmap(bodyColor, tileSize);
            pb.SizeMode = PictureBoxSizeMode.StretchImage;
            return pb;
        }

        private Bitmap CreateEnemyBitmap(Color bodyColor, int tileSize)
        {
            int w = tileSize - 4, h = tileSize - 4;
            Bitmap bmp = new Bitmap(Math.Max(1, w), Math.Max(1, h));
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.Transparent);
                g.FillRectangle(Brushes.DimGray, w / 4, h * 3 / 4, w / 5, h / 4);
                g.FillRectangle(Brushes.DimGray, w * 9 / 20, h * 3 / 4, w / 5, h / 4);
                g.FillRectangle(new SolidBrush(bodyColor), w / 4, h / 3, w / 2, h / 2);
                g.FillEllipse(Brushes.Bisque, w / 3, 2, w / 3, h / 4);
                g.FillEllipse(Brushes.Red, w / 3 + 2, 6, 4, 4);
                g.FillEllipse(Brushes.Red, w * 2 / 3 - 6, 6, 4, 4);
                g.FillRectangle(Brushes.Black, w * 3 / 4, h / 2, w / 5, h / 6);
            }
            return bmp;
        }

        // UI Setup
        private void SetupUI()
        {
            Panel hud = new Panel();
            hud.Size = new Size(this.ClientSize.Width, Constants.HudHeight);
            hud.Location = new Point(0, 0);
            hud.BackColor = Color.FromArgb(15, 15, 40);
            this.Controls.Add(hud);

            _lblLives = new System.Windows.Forms.Label();
            _lblLives.Text = "❤  Lives: " + _gameManager.Player.Lives;
            _lblLives.Font = new Font("Arial", 11, FontStyle.Bold);
            _lblLives.ForeColor = Color.OrangeRed;
            _lblLives.BackColor = Color.Transparent;
            _lblLives.Location = new Point(8, 9);
            _lblLives.Size = new Size(160, 22);
            this.Controls.Add(_lblLives);
            _lblLives.BringToFront();

            _lblScore = new System.Windows.Forms.Label();
            _lblScore.Text = "Score: " + _score;
            _lblScore.Font = new Font("Arial", 11, FontStyle.Bold);
            _lblScore.ForeColor = Color.Gold;
            _lblScore.BackColor = Color.Transparent;
            _lblScore.Location = new Point(this.ClientSize.Width / 2 - 70, 9);
            _lblScore.Size = new Size(160, 22);
            this.Controls.Add(_lblScore);
            _lblScore.BringToFront();

            // Fullscreen button
            System.Windows.Forms.Button btnFS = new System.Windows.Forms.Button();
            btnFS.Text = "⛶ F11";
            btnFS.Font = new Font("Arial", 8, FontStyle.Bold);
            btnFS.Size = new Size(70, 26);
            btnFS.Location = new Point(this.ClientSize.Width - 80, 7);
            btnFS.BackColor = Color.FromArgb(40, 40, 80);
            btnFS.ForeColor = Color.Cyan;
            btnFS.FlatStyle = FlatStyle.Flat;
            btnFS.FlatAppearance.BorderColor = Color.FromArgb(0, 160, 220);
            btnFS.Cursor = Cursors.Hand;
            btnFS.Click += (s, ev) => ToggleFullscreen();
            this.Controls.Add(btnFS);
            btnFS.BringToFront();

            System.Windows.Forms.Label lblTip = new System.Windows.Forms.Label();
            lblTip.Text = "WASD: Move  |  Space: Shoot (horizontal)  |  Reach GREEN EXIT";
            lblTip.Font = new Font("Arial", 7);
            lblTip.ForeColor = Color.FromArgb(100, 100, 140);
            lblTip.BackColor = Color.Transparent;
            lblTip.Location = new Point(170, 13);
            lblTip.Size = new Size(400, 16);
            this.Controls.Add(lblTip);
            lblTip.BringToFront();

            _lblMessage = new System.Windows.Forms.Label();
            _lblMessage.Text = "";
            _lblMessage.Font = new Font("Impact", 28, FontStyle.Bold);
            _lblMessage.ForeColor = Color.Yellow;
            _lblMessage.BackColor = Color.FromArgb(160, 0, 0, 0);
            _lblMessage.Size = new Size(this.ClientSize.Width, 64);
            _lblMessage.Location = new Point(0, this.ClientSize.Height / 2 - 32);
            _lblMessage.TextAlign = ContentAlignment.MiddleCenter;
            _lblMessage.Visible = false;
            this.Controls.Add(_lblMessage);
            _lblMessage.BringToFront();
        }

        // Game Loop
        private void GameTimer_Tick(object sender, EventArgs e)
        {
            if (!_gameManager.Player.IsAlive) return;

            // 1. WASD input
            _gameManager.PlayerService.HandleInput(_keyW, _keyS, _keyA, _keyD);

            // 2. Move player
            _gameManager.PlayerService.TryMove(_walls);
            UpdatePlayerTile();

            // 3. Shoot
            if (_keySpace && !_spacePressedLastFrame)
            {
                Bullet b = _gameManager.PlayerService.CreateBullet();
                PictureBox pbB = CreateBulletPictureBox(b.X, b.Y, true);
                b.Picture = pbB;
                this.Controls.Add(pbB);
                pbB.BringToFront();
                _gameManager.Bullets.Add(b);
            }
            _spacePressedLastFrame = _keySpace;

            // 4. Update enemies
            _gameManager.EnemyService.UpdateEnemies(_walls);
            foreach (Enemy en in _gameManager.Enemies)
                UpdateEnemyTile(en);

            // 5. Enemy fire
            List<Bullet> newBullets = _gameManager.EnemyService.GenerateEnemyBullets();
            foreach (Bullet nb in newBullets)
            {
                PictureBox pbB = CreateBulletPictureBox(nb.X, nb.Y, false);
                nb.Picture = pbB;
                this.Controls.Add(pbB);
                pbB.BringToFront();
                _gameManager.Bullets.Add(nb);
            }

            // 6. Move bullets + collision
            List<Bullet> toRemove = new List<Bullet>();
            foreach (Bullet b in _gameManager.Bullets)
            {
                b.Update();

                if (b.X < 0 || b.X > this.Width || b.Y < 0 || b.Y > this.Height)
                { toRemove.Add(b); continue; }

                System.Drawing.Rectangle bRect =
                    new System.Drawing.Rectangle(b.X, b.Y, 8, 8);
                if (CollisionHelper.WouldCollideWithWall(bRect, _walls))
                { toRemove.Add(b); continue; }

                if (b.IsPlayerBullet)
                {
                    foreach (Enemy en in _gameManager.Enemies)
                    {
                        if (!en.IsAlive) continue;
                        if (b.Picture != null && en.Picture != null &&
                            CollisionHelper.IsColliding(b.Picture, en.Picture))
                        {
                            en.TakeDamage();
                            toRemove.Add(b);
                            if (en.IsDead()) { _score += 50; UpdateScoreLabel(); }
                            break;
                        }
                    }
                }
                else
                {
                    if (b.Picture != null && _pbPlayer != null &&
                        CollisionHelper.IsColliding(b.Picture, _pbPlayer))
                    {
                        _gameManager.Player.TakeDamage();
                        UpdateLivesLabel();
                        toRemove.Add(b);
                    }
                }
            }

            foreach (Bullet b in toRemove)
            {
                if (b.Picture != null)
                { this.Controls.Remove(b.Picture); b.Picture.Dispose(); }
                _gameManager.Bullets.Remove(b);
            }

            // 7. Heal items
            foreach (HealItem h in _gameManager.HealItems)
            {
                if (!h.IsAlive) continue;
                if (h.Picture != null && _pbPlayer != null &&
                    CollisionHelper.IsColliding(h.Picture, _pbPlayer))
                {
                    h.Collect();
                    this.Controls.Remove(h.Picture);
                    _gameManager.Player.Heal();
                    UpdateLivesLabel();
                    _score += 10;
                    UpdateScoreLabel();
                }
            }

            // 8. Exit check
            if (_exitTile != null && _pbPlayer != null &&
                CollisionHelper.IsCollidingWithRect(_pbPlayer, _exitTile.Bounds))
            { WinGame(); return; }

            // 9. Game over
            if (_gameManager.Player.IsDead())
            { GameOver(); return; }

            // 10. Sync all events
            _gameManager.Player.SyncPosition();
            _pbPlayer.BringToFront();
            _lblLives.BringToFront();
            _lblScore.BringToFront();
            _lblMessage.BringToFront();
        }

        private void UpdatePlayerTile()
        {
            int t = _currentTileSize;
            _gameManager.Player.TileCol = _gameManager.Player.X / t;
            _gameManager.Player.TileRow = (_gameManager.Player.Y - Constants.HudHeight) / t;
        }

        private void UpdateEnemyTile(Enemy en)
        {
            int t = _currentTileSize;
            en.TileCol = en.X / t;
            en.TileRow = (en.Y - Constants.HudHeight) / t;
        }

        // Bullet
        private PictureBox CreateBulletPictureBox(int x, int y, bool isPlayer)
        {
            PictureBox pb = new PictureBox();
            pb.Size = new Size(16, 6);
            pb.Location = new Point(x, y);
            pb.BackColor = Color.Transparent;

            Bitmap bmp = new Bitmap(16, 6);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.Transparent);
                Color c = isPlayer ? Color.Cyan : Color.OrangeRed;
                g.FillRectangle(new SolidBrush(c), 0, 1, 16, 4);
                int tipX = isPlayer
                    ? (_gameManager.Player.LastHorizontalDirection >= 0 ? 13 : 0)
                    : 0;
                g.FillRectangle(Brushes.White, tipX, 2, 3, 2);
            }
            pb.Image = bmp;
            return pb;
        }

        // Win / Lose
        private void WinGame()
        {
            _gameTimer.Stop();
            _gameManager.Score = _score;
            _gameManager.SaveScore();

            _lblMessage.Text = "VICTORY!";
            _lblMessage.ForeColor = Color.LimeGreen;
            _lblMessage.Visible = true;
            _lblMessage.BringToFront();

            System.Windows.Forms.Timer t = new System.Windows.Forms.Timer();
            t.Interval = 2000;
            t.Tick += (s, ev) =>
            {
                t.Stop();
                MessageBox.Show(
                    "You escaped the maze!\nFinal Score: " + _score,
                    "VICTORY - Maze Hunter",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            };
            t.Start();
        }

        private void GameOver()
        {
            _gameTimer.Stop();
            _gameManager.Score = _score;
            _gameManager.SaveScore();

            _lblMessage.Text = "GAME OVER";
            _lblMessage.ForeColor = Color.OrangeRed;
            _lblMessage.Visible = true;
            _lblMessage.BringToFront();

            System.Windows.Forms.Timer t = new System.Windows.Forms.Timer();
            t.Interval = 2000;
            t.Tick += (s, ev) =>
            {
                t.Stop();
                DialogResult result = MessageBox.Show(
                    "You were eliminated!\nScore: " + _score + "\n\nPlay Again?",
                    "GAME OVER - Maze Hunter",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes) RestartGame();
                else this.Close();
            };
            t.Start();
        }

        private void RestartGame()
        {
            _gameTimer.Stop();
            this.Controls.Clear();
            _walls.Clear();
            _bulletPictures.Clear();
            _exitTile = null;
            _keyW = _keyS = _keyA = _keyD = _keySpace = false;
            _spacePressedLastFrame = false;
            SetupGame();
        }

        // Label updates
        private void UpdateLivesLabel()
        {
            _lblLives.Text = "❤  Lives: " + _gameManager.Player.Lives;
        }

        private void UpdateScoreLabel()
        {
            _lblScore.Text = "Score: " + _score;
        }

        // Key Events
        private void GameForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.W) _keyW = true;
            if (e.KeyCode == Keys.S) _keyS = true;
            if (e.KeyCode == Keys.A) _keyA = true;
            if (e.KeyCode == Keys.D) _keyD = true;
            if (e.KeyCode == Keys.Space) _keySpace = true;
            if (e.KeyCode == Keys.F11) ToggleFullscreen();
            e.SuppressKeyPress = true;
        }

        private void GameForm_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.W) _keyW = false;
            if (e.KeyCode == Keys.S) _keyS = false;
            if (e.KeyCode == Keys.A) _keyA = false;
            if (e.KeyCode == Keys.D) _keyD = false;
            if (e.KeyCode == Keys.Space) _keySpace = false;
        }
    }
}
