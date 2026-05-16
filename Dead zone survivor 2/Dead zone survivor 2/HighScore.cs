using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using Dead_zone_survivor_2.Properties;

namespace Dead_zone_survivor_2
{
    public partial class HighScore : UserControl
    {
        public HighScore()
        {
            InitializeComponent();
            SetupUI();
        }

        private void SetupUI()
        {
            this.BackgroundImage = Resources.background4;
            this.BackgroundImageLayout = ImageLayout.Stretch;
            this.Dock = DockStyle.Fill;

            // ── Main Panel ─────────────────────────────────────────
            Panel mainPanel = new Panel();
            mainPanel.Size = new Size(600, 520);
            mainPanel.BackColor = Color.FromArgb(210, 10, 10, 10);
            mainPanel.Anchor = AnchorStyles.None;
            this.Controls.Add(mainPanel);

            mainPanel.Paint += (s, e) => {
                e.Graphics.DrawRectangle(
                    new Pen(Color.FromArgb(180, 130, 40), 2),
                    1, 1, mainPanel.Width - 2, mainPanel.Height - 2);
            };

            // ── Title ──────────────────────────────────────────────
            Label lblTitle = new Label();
            lblTitle.Text = "HIGH SCORES";
            lblTitle.Font = new Font("Impact", 36F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(255, 210, 80);
            lblTitle.BackColor = Color.Transparent;
            lblTitle.AutoSize = false;
            lblTitle.Size = new Size(580, 65);
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            lblTitle.Location = new Point(10, 10);
            mainPanel.Controls.Add(lblTitle);

            // ── Divider ────────────────────────────────────────────
            Panel divider = new Panel();
            divider.Size = new Size(560, 2);
            divider.BackColor = Color.FromArgb(180, 130, 40);
            divider.Location = new Point(20, 80);
            mainPanel.Controls.Add(divider);

            // ── Column Headers ─────────────────────────────────────
            Panel headerPanel = new Panel();
            headerPanel.Size = new Size(560, 35);
            headerPanel.BackColor = Color.FromArgb(150, 30, 30, 30);
            headerPanel.Location = new Point(20, 88);
            mainPanel.Controls.Add(headerPanel);

            AddHeaderLabel(headerPanel, "#", 0, 50);
            AddHeaderLabel(headerPanel, "SCORE", 55, 150);
            AddHeaderLabel(headerPanel, "LEVEL", 210, 100);
            AddHeaderLabel(headerPanel, "DATE", 315, 230);

            // ── Scores List ────────────────────────────────────────
            Panel scoresPanel = new Panel();
            scoresPanel.Size = new Size(560, 340);
            scoresPanel.BackColor = Color.Transparent;
            scoresPanel.Location = new Point(20, 128);
            mainPanel.Controls.Add(scoresPanel);

            LoadScores(scoresPanel);

            // ── Back Button ────────────────────────────────────────
            Button btnBack = new Button();
            btnBack.Text = "BACK";
            btnBack.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnBack.Size = new Size(150, 45);
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.BackColor = Color.FromArgb(180, 20, 20, 20);
            btnBack.ForeColor = Color.FromArgb(255, 210, 80);
            btnBack.FlatAppearance.BorderColor = Color.FromArgb(180, 130, 40);
            btnBack.FlatAppearance.BorderSize = 2;
            btnBack.Cursor = Cursors.Hand;
            btnBack.Location = new Point(225, 468);
            btnBack.Click += (s, e) => {
                this.Visible = false;
                if (ZombieShooter.Form1.instance != null)
                    ZombieShooter.Form1.instance.ShowMenu();
            };
            mainPanel.Controls.Add(btnBack);

            this.Load += (s, e) => CenterPanel(mainPanel);
            this.Resize += (s, e) => CenterPanel(mainPanel);
        }

        private void LoadScores(Panel panel)
        {
            panel.Controls.Clear();
            var scores = ScoreManager.GetTopScores(10);

            if (scores.Count == 0)
            {
                Label lblEmpty = new Label();
                lblEmpty.Text = "No scores yet!\nPlay the game to set a record.";
                lblEmpty.Font = new Font("Segoe UI", 13F);
                lblEmpty.ForeColor = Color.FromArgb(180, 180, 180);
                lblEmpty.BackColor = Color.Transparent;
                lblEmpty.AutoSize = false;
                lblEmpty.Size = new Size(540, 100);
                lblEmpty.TextAlign = ContentAlignment.MiddleCenter;
                lblEmpty.Location = new Point(10, 100);
                panel.Controls.Add(lblEmpty);
                return;
            }

            for (int i = 0; i < scores.Count; i++)
            {
                var entry = scores[i];
                Panel rowPanel = new Panel();
                rowPanel.Size = new Size(560, 32);
                rowPanel.Location = new Point(0, i * 34);
                rowPanel.BackColor = i % 2 == 0
                    ? Color.FromArgb(60, 255, 255, 255)
                    : Color.Transparent;
                panel.Controls.Add(rowPanel);

                // Rank color
                Color rankColor = i == 0 ? Color.Gold :
                                  i == 1 ? Color.Silver :
                                  i == 2 ? Color.FromArgb(205, 127, 50) :
                                  Color.White;

                // Rank
                Label lblRank = new Label();
                lblRank.Text = (i + 1).ToString();
                lblRank.Font = new Font("Impact", 13F, i < 3 ? FontStyle.Bold : FontStyle.Regular);
                lblRank.ForeColor = rankColor;
                lblRank.BackColor = Color.Transparent;
                lblRank.Size = new Size(50, 30);
                lblRank.TextAlign = ContentAlignment.MiddleCenter;
                lblRank.Location = new Point(0, 1);
                rowPanel.Controls.Add(lblRank);

                // Score
                Label lblScore = new Label();
                lblScore.Text = entry.Score.ToString();
                lblScore.Font = new Font("Consolas", 12F, FontStyle.Bold);
                lblScore.ForeColor = rankColor;
                lblScore.BackColor = Color.Transparent;
                lblScore.Size = new Size(150, 30);
                lblScore.TextAlign = ContentAlignment.MiddleLeft;
                lblScore.Location = new Point(55, 1);
                rowPanel.Controls.Add(lblScore);

                // Level
                Label lblLevel = new Label();
                lblLevel.Text = "Lv. " + entry.Level.ToString();
                lblLevel.Font = new Font("Consolas", 12F);
                lblLevel.ForeColor = Color.Cyan;
                lblLevel.BackColor = Color.Transparent;
                lblLevel.Size = new Size(100, 30);
                lblLevel.TextAlign = ContentAlignment.MiddleLeft;
                lblLevel.Location = new Point(210, 1);
                rowPanel.Controls.Add(lblLevel);

                // Date
                Label lblDate = new Label();
                lblDate.Text = entry.Date.ToString("MM/dd  HH:mm");
                lblDate.Font = new Font("Consolas", 11F);
                lblDate.ForeColor = Color.FromArgb(180, 180, 180);
                lblDate.BackColor = Color.Transparent;
                lblDate.Size = new Size(230, 30);
                lblDate.TextAlign = ContentAlignment.MiddleLeft;
                lblDate.Location = new Point(315, 1);
                rowPanel.Controls.Add(lblDate);
            }
        }

        private void AddHeaderLabel(Panel parent, string text, int x, int width)
        {
            Label lbl = new Label();
            lbl.Text = text;
            lbl.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lbl.ForeColor = Color.FromArgb(255, 210, 80);
            lbl.BackColor = Color.Transparent;
            lbl.Size = new Size(width, 35);
            lbl.TextAlign = ContentAlignment.MiddleLeft;
            lbl.Location = new Point(x, 0);
            parent.Controls.Add(lbl);
        }

        private void CenterPanel(Panel panel)
        {
            panel.Location = new Point(
                (this.ClientSize.Width - panel.Width) / 2,
                (this.ClientSize.Height - panel.Height) / 2);
        }

        // Refresh scores when visible
        protected override void OnVisibleChanged(EventArgs e)
        {
            base.OnVisibleChanged(e);
            if (this.Visible)
            {
                foreach (Control c in this.Controls)
                {
                    if (c is Panel main)
                    {
                        foreach (Control mc in main.Controls)
                        {
                            if (mc is Panel scores && scores.Location.Y == 128)
                            {
                                LoadScores(scores);
                                break;
                            }
                        }
                        break;
                    }
                }
            }
        }
    }
}