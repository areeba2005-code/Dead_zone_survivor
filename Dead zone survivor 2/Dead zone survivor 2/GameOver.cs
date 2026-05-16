using System;
using System.Drawing;
using System.Windows.Forms;
using Dead_zone_survivor_2.Properties;

namespace Dead_zone_survivor_2
{
    public partial class GameOver : UserControl
    {
        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public int FinalScore { get; set; } = 0;

        private Label lblScoreNum;
        private Label lblLevelNum;

        public GameOver()
        {
            InitializeComponent();
            SetupUI();
        }

        private void SetupUI()
        {
            this.BackgroundImage = Resources.background2;
            this.BackgroundImageLayout = ImageLayout.Stretch;
            this.Dock = DockStyle.Fill;

            Panel overlayPanel = new Panel();
            overlayPanel.Size = new Size(440, 360);
            overlayPanel.BackColor = Color.FromArgb(200, 10, 10, 10);
            overlayPanel.Anchor = AnchorStyles.None;
            this.Controls.Add(overlayPanel);

            overlayPanel.Paint += (s, e) => {
                e.Graphics.DrawRectangle(
                    new System.Drawing.Pen(Color.White),
                    1, 1, overlayPanel.Width - 3, overlayPanel.Height - 3);
            };

            // GAME OVER
            Label lblGameOver = new Label();
            lblGameOver.Text = "GAME OVER";
            lblGameOver.Font = new Font("Impact", 42F, FontStyle.Bold);
            lblGameOver.ForeColor = Color.White;
            lblGameOver.BackColor = Color.Transparent;
            lblGameOver.AutoSize = false;
            lblGameOver.Size = new Size(420, 80);
            lblGameOver.TextAlign = ContentAlignment.MiddleCenter;
            lblGameOver.Location = new Point(10, 15);
            lblGameOver.Paint += (s, e) => {
                e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                var path = new System.Drawing.Drawing2D.GraphicsPath();
                path.AddString("GAME OVER", lblGameOver.Font.FontFamily,
                    (int)lblGameOver.Font.Style, e.Graphics.DpiY * 42F / 72,
                    new Rectangle(0, 0, lblGameOver.Width, lblGameOver.Height),
                    new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center });
                e.Graphics.DrawPath(new System.Drawing.Pen(Color.Black, 5), path);
                e.Graphics.FillPath(new SolidBrush(Color.White), path);
            };
            overlayPanel.Controls.Add(lblGameOver);

            // Score title
            Label lblScoreTitle = new Label();
            lblScoreTitle.Text = "SCORE";
            lblScoreTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblScoreTitle.ForeColor = Color.White;
            lblScoreTitle.BackColor = Color.Transparent;
            lblScoreTitle.AutoSize = false;
            lblScoreTitle.Size = new Size(200, 30);
            lblScoreTitle.TextAlign = ContentAlignment.MiddleCenter;
            lblScoreTitle.Location = new Point(10, 105);
            overlayPanel.Controls.Add(lblScoreTitle);

            // Level title
            Label lblLevelTitle = new Label();
            lblLevelTitle.Text = "LEVEL REACHED";
            lblLevelTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblLevelTitle.ForeColor = Color.Cyan;
            lblLevelTitle.BackColor = Color.Transparent;
            lblLevelTitle.AutoSize = false;
            lblLevelTitle.Size = new Size(210, 30);
            lblLevelTitle.TextAlign = ContentAlignment.MiddleCenter;
            lblLevelTitle.Location = new Point(220, 105);
            overlayPanel.Controls.Add(lblLevelTitle);

            // Score number
            lblScoreNum = new Label();
            lblScoreNum.Text = "0";
            lblScoreNum.Font = new Font("Impact", 36F, FontStyle.Bold);
            lblScoreNum.ForeColor = Color.White;
            lblScoreNum.BackColor = Color.Transparent;
            lblScoreNum.AutoSize = false;
            lblScoreNum.Size = new Size(200, 70);
            lblScoreNum.TextAlign = ContentAlignment.MiddleCenter;
            lblScoreNum.Location = new Point(10, 138);
            overlayPanel.Controls.Add(lblScoreNum);

            // Level number
            lblLevelNum = new Label();
            lblLevelNum.Text = "1";
            lblLevelNum.Font = new Font("Impact", 36F, FontStyle.Bold);
            lblLevelNum.ForeColor = Color.Cyan;
            lblLevelNum.BackColor = Color.Transparent;
            lblLevelNum.AutoSize = false;
            lblLevelNum.Size = new Size(210, 70);
            lblLevelNum.TextAlign = ContentAlignment.MiddleCenter;
            lblLevelNum.Location = new Point(220, 138);
            overlayPanel.Controls.Add(lblLevelNum);

            // Play Again
            Button btnReplay = new Button();
            btnReplay.Text = "PLAY AGAIN";
            btnReplay.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnReplay.Size = new Size(180, 48);
            btnReplay.Location = new Point(20, 295);
            btnReplay.FlatStyle = FlatStyle.Flat;
            btnReplay.BackColor = Color.FromArgb(180, 20, 20, 20);
            btnReplay.ForeColor = Color.FromArgb(255, 210, 80);
            btnReplay.FlatAppearance.BorderColor = Color.FromArgb(180, 130, 40);
            btnReplay.FlatAppearance.BorderSize = 2;
            btnReplay.Cursor = Cursors.Hand;
            btnReplay.Click += BtnReplay_Click;
            overlayPanel.Controls.Add(btnReplay);

            // Home
            Button btnHome = new Button();
            btnHome.Text = "HOME";
            btnHome.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnHome.Size = new Size(180, 48);
            btnHome.Location = new Point(240, 295);
            btnHome.FlatStyle = FlatStyle.Flat;
            btnHome.BackColor = Color.FromArgb(180, 20, 20, 20);
            btnHome.ForeColor = Color.FromArgb(100, 200, 100);
            btnHome.FlatAppearance.BorderColor = Color.FromArgb(60, 160, 60);
            btnHome.FlatAppearance.BorderSize = 2;
            btnHome.Cursor = Cursors.Hand;
            btnHome.Click += BtnHome_Click;
            overlayPanel.Controls.Add(btnHome);

            this.Load += (s, e) => CenterPanel(overlayPanel);
            this.Resize += (s, e) => CenterPanel(overlayPanel);
        }

        private void CenterPanel(Panel panel)
        {
            panel.Location = new Point(
                (this.ClientSize.Width - panel.Width) / 2,
                (this.ClientSize.Height - panel.Height) / 2);
        }

        public void ShowScore(int score, int level)
        {
            FinalScore = score;
            if (lblScoreNum != null) lblScoreNum.Text = score.ToString();
            if (lblLevelNum != null) lblLevelNum.Text = level.ToString();
        }

        private void BtnReplay_Click(object sender, EventArgs e)
        {
            this.Visible = false;
            if (this.Parent != null)
            {
                foreach (Control c in this.Parent.Controls)
                {
                    if (c is Game game)
                    {
                        game.RestartGame();
                        game.Visible = true;
                        game.BringToFront();
                        game.Enabled = true;
                        game.Focus();
                        return;
                    }
                }
            }
        }

        private void BtnHome_Click(object sender, EventArgs e)
        {
            this.Visible = false;
            if (ZombieShooter.Form1.instance != null)
                ZombieShooter.Form1.instance.ShowMenu();
        }
    }
}