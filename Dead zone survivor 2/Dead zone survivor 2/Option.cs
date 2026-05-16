using System;
using System.Drawing;
using System.Windows.Forms;
using Dead_zone_survivor_2.Properties;

namespace Dead_zone_survivor_2
{
    public partial class Options : UserControl
    {
        public static int ZombieSpeed = 2;

        private Button btnMedium;
        private Button btnHard;

        public Options()
        {
            InitializeComponent();
            SetupUI();
        }

        private void SetupUI()
        {
            this.BackgroundImage = Resources.background3;
            this.BackgroundImageLayout = ImageLayout.Stretch;
            this.Dock = DockStyle.Fill;

            // ── Main Panel ─────────────────────────────────────────
            Panel mainPanel = new Panel();
            mainPanel.Size = new Size(600, 500);
            mainPanel.BackColor = Color.FromArgb(210, 10, 10, 10);
            mainPanel.Anchor = AnchorStyles.None;
            this.Controls.Add(mainPanel);

            mainPanel.Paint += (s, e) => {
                e.Graphics.DrawRectangle(
                    new Pen(Color.FromArgb(180, 130, 40), 2),
                    1, 1, mainPanel.Width - 2, mainPanel.Height - 2);
            };

            // ── OPTIONS Title ──────────────────────────────────────
            Label lblTitle = new Label();
            lblTitle.Text = "OPTIONS";
            lblTitle.Font = new Font("Impact", 36F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(255, 210, 80);
            lblTitle.BackColor = Color.Transparent;
            lblTitle.AutoSize = false;
            lblTitle.Size = new Size(580, 70);
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            lblTitle.Location = new Point(10, 15);
            mainPanel.Controls.Add(lblTitle);

            // ── Divider ────────────────────────────────────────────
            Panel divider = new Panel();
            divider.Size = new Size(560, 2);
            divider.BackColor = Color.FromArgb(180, 130, 40);
            divider.Location = new Point(20, 90);
            mainPanel.Controls.Add(divider);

            // ── SECTION 1: CONTROLS ────────────────────────────────
            Label lblControlsHead = new Label();
            lblControlsHead.Text = "CONTROLS";
            lblControlsHead.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblControlsHead.ForeColor = Color.FromArgb(255, 210, 80);
            lblControlsHead.BackColor = Color.Transparent;
            lblControlsHead.AutoSize = true;
            lblControlsHead.Location = new Point(25, 105);
            mainPanel.Controls.Add(lblControlsHead);

            Label lblControls = new Label();
            lblControls.Text = "W  —  Move Up\nS  —  Move Down\nA  —  Move Left\nD  —  Move Right\nSPACE  —  Shoot";
            lblControls.Font = new Font("Consolas", 11F);
            lblControls.ForeColor = Color.White;
            lblControls.BackColor = Color.Transparent;
            lblControls.AutoSize = true;
            lblControls.Location = new Point(40, 135);
            mainPanel.Controls.Add(lblControls);

            // ── SECTION 2: DIFFICULTY ──────────────────────────────
            Panel divider2 = new Panel();
            divider2.Size = new Size(560, 1);
            divider2.BackColor = Color.FromArgb(100, 130, 40);
            divider2.Location = new Point(20, 255);
            mainPanel.Controls.Add(divider2);

            Label lblDiffHead = new Label();
            lblDiffHead.Text = "DIFFICULTY";
            lblDiffHead.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblDiffHead.ForeColor = Color.FromArgb(255, 210, 80);
            lblDiffHead.BackColor = Color.Transparent;
            lblDiffHead.AutoSize = true;
            lblDiffHead.Location = new Point(25, 268);
            mainPanel.Controls.Add(lblDiffHead);

            Button btnEasy = CreateDiffButton("EASY", Color.FromArgb(50, 150, 50), new Point(30, 305));
            btnMedium = CreateDiffButton("MEDIUM", Color.FromArgb(200, 160, 0), new Point(210, 305));
            btnHard = CreateDiffButton("HARD", Color.FromArgb(180, 40, 40), new Point(390, 305));

            btnEasy.Click += (s, e) => {
                ZombieSpeed = 1;
                HighlightDiff(btnEasy, btnMedium, btnHard);
            };
            btnMedium.Click += (s, e) => {
                ZombieSpeed = 2;
                HighlightDiff(btnMedium, btnEasy, btnHard);
            };
            btnHard.Click += (s, e) => {
                ZombieSpeed = 4;
                HighlightDiff(btnHard, btnEasy, btnMedium);
            };

            mainPanel.Controls.Add(btnEasy);
            mainPanel.Controls.Add(btnMedium);
            mainPanel.Controls.Add(btnHard);

            // ── SECTION 3: ABOUT ───────────────────────────────────
            Panel divider3 = new Panel();
            divider3.Size = new Size(560, 1);
            divider3.BackColor = Color.FromArgb(100, 130, 40);
            divider3.Location = new Point(20, 370);
            mainPanel.Controls.Add(divider3);

            Label lblAboutHead = new Label();
            lblAboutHead.Text = "ABOUT";
            lblAboutHead.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblAboutHead.ForeColor = Color.FromArgb(255, 210, 80);
            lblAboutHead.BackColor = Color.Transparent;
            lblAboutHead.AutoSize = true;
            lblAboutHead.Location = new Point(25, 383);
            mainPanel.Controls.Add(lblAboutHead);

            Label lblAbout = new Label();
            lblAbout.Text = "Dead Zone Survivor  |  Version 1.0\nSurvive as long as you can!";
            lblAbout.Font = new Font("Consolas", 10F);
            lblAbout.ForeColor = Color.FromArgb(200, 200, 200);
            lblAbout.BackColor = Color.Transparent;
            lblAbout.AutoSize = true;
            lblAbout.Location = new Point(40, 408);
            mainPanel.Controls.Add(lblAbout);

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
            btnBack.Location = new Point(225, 445);
            btnBack.Click += (s, e) => {
                this.Visible = false;
                if (ZombieShooter.Form1.instance != null)
                    ZombieShooter.Form1.instance.ShowMenu();
            };
            mainPanel.Controls.Add(btnBack);

            this.Load += (s, e) => CenterPanel(mainPanel);
            this.Resize += (s, e) => CenterPanel(mainPanel);
        }

        private Button CreateDiffButton(string text, Color borderColor, Point location)
        {
            Button btn = new Button();
            btn.Text = text;
            btn.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btn.Size = new Size(155, 45);
            btn.FlatStyle = FlatStyle.Flat;
            btn.BackColor = Color.FromArgb(150, 20, 20, 20);
            btn.ForeColor = Color.White;
            btn.FlatAppearance.BorderColor = borderColor;
            btn.FlatAppearance.BorderSize = 2;
            btn.Cursor = Cursors.Hand;
            btn.Location = location;
            return btn;
        }

        private void HighlightDiff(Button selected, Button other1, Button other2)
        {
            selected.BackColor = Color.FromArgb(200, 40, 40, 40);
            selected.ForeColor = Color.FromArgb(255, 210, 80);
            other1.BackColor = Color.FromArgb(150, 20, 20, 20);
            other1.ForeColor = Color.White;
            other2.BackColor = Color.FromArgb(150, 20, 20, 20);
            other2.ForeColor = Color.White;
        }

        private void CenterPanel(Panel panel)
        {
            panel.Location = new Point(
                (this.ClientSize.Width - panel.Width) / 2,
                (this.ClientSize.Height - panel.Height) / 2
            );
        }
    }
}