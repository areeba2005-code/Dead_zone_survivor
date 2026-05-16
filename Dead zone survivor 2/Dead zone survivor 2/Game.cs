using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using Timer = System.Windows.Forms.Timer;
using Dead_zone_survivor_2.Properties;

namespace Dead_zone_survivor_2
{
    public partial class Game : UserControl
    {
        Timer timer = new Timer();
        bool goLeft, goRight, goUp, goDown;
        string facing = "Up";

        int speed = 12;
        int ammo = 30;
        int maxAmmo = 30;
        int score = 0;
        int level = 1;
        int killsThisLevel = 0;
        int killsPerLevel = 5; // har 5 kills pe level up
        int zombieCount = 5;
        int playerHealth = 100;
        bool isReloading = false;

        int damageCooldown = 0;
        const int DAMAGE_COOLDOWN_MAX = 60;

        int zombieSpeed => Options.ZombieSpeed + (level - 1); // level ke saath speed barhti hai

        Random rand = new Random();
        List<PictureBox> zombies = new List<PictureBox>();
        List<PictureBox> bullets = new List<PictureBox>();

        // Level up label
        Label lblLevelUp = new Label();

        public Game()
        {
            InitializeComponent();

            this.DoubleBuffered = true;
            this.SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer, true);

            lblAmmo.Parent = this;
            lblScore.Parent = this;
            lblZombies.Parent = this;
            lblHealthText.Parent = this;

            this.Focus();
            this.KeyDown += new KeyEventHandler(Game_KeyDown);
            this.KeyUp += new KeyEventHandler(Game_KeyUp);

            SetupCustomUI();

            this.BackgroundImage = Resources.background1;
            this.BackgroundImageLayout = ImageLayout.Stretch;

            timer.Interval = 20;
            timer.Tick += GameLoop;
            timer.Start();

            picPlayer.Size = new Size(50, 50);
            picPlayer.SizeMode = PictureBoxSizeMode.StretchImage;
            picPlayer.BackColor = Color.Transparent;
            picPlayer.Image = Resources.playerup;
            picPlayer.Parent = this;

            SpawnZombies(zombieCount);
            picPlayer.BringToFront();
        }

        public void RestartGame()
        {
            foreach (var z in zombies) { this.Controls.Remove(z); z.Dispose(); }
            foreach (var b in bullets) { this.Controls.Remove(b); b.Dispose(); }
            zombies.Clear();
            bullets.Clear();

            score = 0;
            level = 1;
            killsThisLevel = 0;
            zombieCount = 5;
            ammo = maxAmmo;
            playerHealth = 100;
            isReloading = false;
            damageCooldown = 0;
            goLeft = goRight = goUp = goDown = false;

            picPlayer.Left = this.Width / 2;
            picPlayer.Top = this.Height / 2;
            picPlayer.Image = Resources.playerup;

            healthBar.Value = 100;

            SpawnZombies(zombieCount);
            picPlayer.BringToFront();
            timer.Start();
        }

        private void ShowGameOver()
        {
            timer.Stop();
            this.Enabled = false;

            // Score save karo
            ScoreManager.SaveScore(score, level);

            var form = ZombieShooter.Form1.instance;
            if (form == null) return;

            GameOver gameOverScreen = null;
            foreach (Control c in form.Controls)
            {
                if (c is GameOver go)
                {
                    gameOverScreen = go;
                    break;
                }
            }

            if (gameOverScreen == null)
            {
                gameOverScreen = new GameOver();
                gameOverScreen.Dock = DockStyle.Fill;
                form.Controls.Add(gameOverScreen);
            }

            gameOverScreen.ShowScore(score, level);
            gameOverScreen.Visible = true;
            gameOverScreen.BringToFront();
            gameOverScreen.Enabled = true;
        }

        private void LevelUp()
        {
            level++;
            killsThisLevel = 0;
            zombieCount = 5 + level; // har level pe ek zombie zyada

            // Level up message dikhao
            lblLevelUp.Text = "LEVEL " + level + "!";
            lblLevelUp.Visible = true;

            Timer hideTimer = new Timer { Interval = 2000 };
            hideTimer.Tick += (s, e) => {
                lblLevelUp.Visible = false;
                hideTimer.Stop();
                hideTimer.Dispose();
            };
            hideTimer.Start();
        }

        private void SetupCustomUI()
        {
            Font gameFont = new Font("Segoe UI", 11, FontStyle.Bold);

            Panel hudPanel = new Panel();
            hudPanel.Dock = DockStyle.Top;
            hudPanel.Height = 55;
            hudPanel.BackColor = Color.Transparent;
            this.Controls.Add(hudPanel);

            int startX = 15;

            lblAmmo.Parent = hudPanel;
            lblAmmo.BackColor = Color.Transparent;
            lblAmmo.ForeColor = Color.Gold;
            lblAmmo.Font = gameFont;
            lblAmmo.Image = new Bitmap(Resources.bullet, new Size(46, 46));
            lblAmmo.ImageAlign = ContentAlignment.MiddleLeft;
            lblAmmo.TextAlign = ContentAlignment.MiddleRight;
            lblAmmo.AutoSize = false;
            lblAmmo.Size = new Size(160, 45);
            lblAmmo.Location = new Point(startX, 5);
            lblAmmo.Padding = new Padding(30, 0, 5, 0);

            lblScore.Parent = hudPanel;
            lblScore.BackColor = Color.Transparent;
            lblScore.ForeColor = Color.Red;
            lblScore.Font = gameFont;
            lblScore.Image = new Bitmap(Resources.kill, new Size(46, 46));
            lblScore.ImageAlign = ContentAlignment.MiddleLeft;
            lblScore.TextAlign = ContentAlignment.MiddleRight;
            lblScore.AutoSize = false;
            lblScore.Size = new Size(150, 45);
            lblScore.Padding = new Padding(30, 0, 10, 0);
            lblScore.Anchor = AnchorStyles.Top;

            lblHealthText.Parent = hudPanel;
            lblHealthText.BackColor = Color.Transparent;
            lblHealthText.ForeColor = Color.White;
            lblHealthText.Font = gameFont;
            lblHealthText.Text = "Health";
            lblHealthText.AutoSize = false;
            lblHealthText.Size = new Size(160, 45);
            lblHealthText.Image = new Bitmap(Resources.healthbar, new Size(46, 46));
            lblHealthText.ImageAlign = ContentAlignment.MiddleLeft;
            lblHealthText.TextAlign = ContentAlignment.MiddleRight;
            lblHealthText.Padding = new Padding(30, 0, 5, 0);
            lblHealthText.Anchor = AnchorStyles.Top | AnchorStyles.Right;

            healthBar.Parent = hudPanel;
            healthBar.Size = new Size(120, 18);
            healthBar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            healthBar.ForeColor = Color.LimeGreen;
            healthBar.BackColor = Color.DarkGray;
            healthBar.Minimum = 0;
            healthBar.Maximum = 100;
            healthBar.Value = 100;

            // Level label in HUD
            Label lblLevelHUD = new Label();
            lblLevelHUD.Name = "lblLevelHUD";
            lblLevelHUD.BackColor = Color.Transparent;
            lblLevelHUD.ForeColor = Color.Cyan;
            lblLevelHUD.Font = gameFont;
            lblLevelHUD.AutoSize = false;
            lblLevelHUD.Size = new Size(120, 45);
            lblLevelHUD.TextAlign = ContentAlignment.MiddleCenter;
            lblLevelHUD.Anchor = AnchorStyles.Top;
            hudPanel.Controls.Add(lblLevelHUD);

            // Level Up popup label
            lblLevelUp.Text = "LEVEL UP!";
            lblLevelUp.Font = new Font("Impact", 40F, FontStyle.Bold);
            lblLevelUp.ForeColor = Color.FromArgb(255, 210, 80);
            lblLevelUp.BackColor = Color.Transparent;
            lblLevelUp.AutoSize = true;
            lblLevelUp.Visible = false;
            this.Controls.Add(lblLevelUp);

            this.Load += (s, e) => {
                lblScore.Location = new Point(
                    (this.ClientSize.Width / 2) - (lblScore.Width / 2), 5);
                lblHealthText.Location = new Point(this.ClientSize.Width - 290, 5);
                healthBar.Location = new Point(this.ClientSize.Width - 125, 18);
                lblLevelHUD.Location = new Point(
                    (hudPanel.Width / 2) + 100, 5);
                lblLevelUp.Location = new Point(
                    (this.ClientSize.Width / 2) - 150,
                    (this.ClientSize.Height / 2) - 50);
            };

            this.Resize += (s, e) => {
                lblScore.Location = new Point(
                    (this.ClientSize.Width / 2) - (lblScore.Width / 2), 5);
                lblHealthText.Location = new Point(this.ClientSize.Width - 290, 5);
                healthBar.Location = new Point(this.ClientSize.Width - 125, 18);
                lblLevelHUD.Location = new Point(
                    (hudPanel.Width / 2) + 100, 5);
                lblLevelUp.Location = new Point(
                    (this.ClientSize.Width / 2) - 150,
                    (this.ClientSize.Height / 2) - 50);
            };

            hudPanel.BringToFront();
        }

        private void GameLoop(object sender, EventArgs e)
        {
            if (playerHealth > 0)
            {
                if (damageCooldown > 0)
                    damageCooldown--;

                MovePlayer();
                MoveZombies();
                MoveBullets();
                CheckCollisions();

                lblAmmo.Text = isReloading ? "RELOAD" : "Ammo : " + ammo;
                lblScore.Text = "Kills : " + score;
                lblZombies.Text = "Zombies : " + zombies.Count;

                // Level HUD update
                foreach (Control c in this.Controls)
                {
                    if (c is Panel hudPanel)
                    {
                        foreach (Control hc in hudPanel.Controls)
                        {
                            if (hc.Name == "lblLevelHUD")
                                hc.Text = "Level : " + level;
                        }
                        break;
                    }
                }

                healthBar.Value = Math.Max(0, Math.Min(100, playerHealth));
                picPlayer.BringToFront();
                if (lblLevelUp.Visible) lblLevelUp.BringToFront();
            }
            else
            {
                ShowGameOver();
            }
        }

        private void MovePlayer()
        {
            if (goLeft && picPlayer.Left > 0) picPlayer.Left -= speed;
            if (goRight && picPlayer.Right < this.Width - 60) picPlayer.Left += speed;
            if (goUp && picPlayer.Top > 65) picPlayer.Top -= speed;
            if (goDown && picPlayer.Bottom < this.Height - 10) picPlayer.Top += speed;
        }

        private void MoveZombies()
        {
            foreach (var z in zombies)
            {
                if (z.Left > picPlayer.Left + 10) { z.Left -= zombieSpeed; z.Image = Resources.faceplayer_left; }
                else if (z.Left < picPlayer.Left - 10) { z.Left += zombieSpeed; z.Image = Resources.faceplayer_right; }

                if (z.Top > picPlayer.Top + 10) { z.Top -= zombieSpeed; z.Image = Resources.faceplayer_up; }
                else if (z.Top < picPlayer.Top - 10) { z.Top += zombieSpeed; z.Image = Resources.faceplayer_down; }

                if (z.Bounds.IntersectsWith(picPlayer.Bounds) && damageCooldown == 0)
                {
                    playerHealth -= 10;
                    damageCooldown = DAMAGE_COOLDOWN_MAX;
                }

                z.SendToBack();
            }

            picPlayer.BringToFront();
        }

        private void Game_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.A) { goLeft = true; facing = "Left"; picPlayer.Image = Resources.playerleft; }
            if (e.KeyCode == Keys.D) { goRight = true; facing = "Right"; picPlayer.Image = Resources.playerright; }
            if (e.KeyCode == Keys.W) { goUp = true; facing = "Up"; picPlayer.Image = Resources.playerup; }
            if (e.KeyCode == Keys.S) { goDown = true; facing = "Down"; picPlayer.Image = Resources.playerdown; }

            if (e.KeyCode == Keys.Space && ammo > 0 && !isReloading)
            {
                Shoot(facing);
                ammo--;
                if (ammo <= 0) AutoReload();
            }
        }

        private void AutoReload()
        {
            isReloading = true;
            Timer reloadTimer = new Timer { Interval = 1500 };
            reloadTimer.Tick += (s, ev) => {
                ammo = maxAmmo;
                isReloading = false;
                reloadTimer.Stop();
                reloadTimer.Dispose();
            };
            reloadTimer.Start();
        }

        private void Shoot(string direct)
        {
            PictureBox bullet = new PictureBox
            {
                BackColor = Color.Yellow,
                Size = new Size(8, 8),
                Tag = "bullet",
                Name = direct,
                Left = picPlayer.Left + (picPlayer.Width / 2),
                Top = picPlayer.Top + (picPlayer.Height / 2)
            };
            this.Controls.Add(bullet);
            bullets.Add(bullet);
            bullet.BringToFront();
            picPlayer.BringToFront();
        }

        private void MoveBullets()
        {
            for (int i = bullets.Count - 1; i >= 0; i--)
            {
                var b = bullets[i];
                if (b.Name == "Left") b.Left -= 25;
                if (b.Name == "Right") b.Left += 25;
                if (b.Name == "Up") b.Top -= 25;
                if (b.Name == "Down") b.Top += 25;

                if (b.Left < 0 || b.Left > Width || b.Top < 0 || b.Top > Height)
                {
                    this.Controls.Remove(b);
                    bullets.RemoveAt(i);
                    b.Dispose();
                }
            }
        }

        private void SpawnZombies(int count)
        {
            for (int i = 0; i < count; i++) SpawnZombie();
        }

        private void SpawnZombie()
        {
            int px = picPlayer.Left;
            int py = picPlayer.Top;
            int x, y;
            int minDist = 250;

            do
            {
                x = rand.Next(0, Math.Max(1, this.Width - 50));
                y = rand.Next(100, Math.Max(101, this.Height - 50));
            }
            while (Math.Abs(x - px) < minDist && Math.Abs(y - py) < minDist);

            PictureBox z = new PictureBox
            {
                Size = new Size(45, 45),
                Image = Resources.faceplayer_up,
                SizeMode = PictureBoxSizeMode.StretchImage,
                Tag = "zombie",
                BackColor = Color.Transparent,
                Left = x,
                Top = y
            };

            zombies.Add(z);
            this.Controls.Add(z);
            z.SendToBack();
            picPlayer.BringToFront();
        }

        private void CheckCollisions()
        {
            for (int i = bullets.Count - 1; i >= 0; i--)
            {
                for (int j = zombies.Count - 1; j >= 0; j--)
                {
                    if (bullets[i].Bounds.IntersectsWith(zombies[j].Bounds))
                    {
                        score++;
                        killsThisLevel++;

                        var tempZombie = zombies[j];
                        var tempBullet = bullets[i];
                        this.Controls.Remove(tempZombie);
                        this.Controls.Remove(tempBullet);
                        zombies.RemoveAt(j);
                        bullets.RemoveAt(i);
                        tempZombie.Dispose();
                        tempBullet.Dispose();

                        // Level up check
                        if (killsThisLevel >= killsPerLevel)
                            LevelUp();

                        SpawnZombie();
                        return;
                    }
                }
            }
        }

        private void Game_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.A) goLeft = false;
            if (e.KeyCode == Keys.D) goRight = false;
            if (e.KeyCode == Keys.W) goUp = false;
            if (e.KeyCode == Keys.S) goDown = false;
        }
    }
}