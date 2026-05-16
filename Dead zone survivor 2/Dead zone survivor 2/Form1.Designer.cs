namespace ZombieShooter
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            btnStart = new System.Windows.Forms.Button();
            btnOptions = new System.Windows.Forms.Button();
            btnHighScore = new System.Windows.Forms.Button();
            btnClose = new System.Windows.Forms.Button();
            lblTitle = new System.Windows.Forms.Label();
            SuspendLayout();

            // ── btnStart ───────────────────────────────────────────
            btnStart.BackColor = System.Drawing.Color.FromArgb(180, 20, 20, 20);
            btnStart.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(180, 130, 40);
            btnStart.FlatAppearance.BorderSize = 2;
            btnStart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnStart.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Bold);
            btnStart.ForeColor = System.Drawing.Color.FromArgb(255, 210, 80);
            btnStart.Name = "btnStart";
            btnStart.Size = new System.Drawing.Size(220, 55);
            btnStart.TabIndex = 0;
            btnStart.Text = "▶  START GAME";
            btnStart.UseVisualStyleBackColor = false;
            btnStart.Click += btnStart_Click;

            // ── btnOptions ─────────────────────────────────────────
            btnOptions.BackColor = System.Drawing.Color.FromArgb(180, 20, 20, 20);
            btnOptions.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(180, 130, 40);
            btnOptions.FlatAppearance.BorderSize = 2;
            btnOptions.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnOptions.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Bold);
            btnOptions.ForeColor = System.Drawing.Color.Yellow;
            btnOptions.Name = "btnOptions";
            btnOptions.Size = new System.Drawing.Size(220, 55);
            btnOptions.TabIndex = 1;
            btnOptions.Text = "⚙  OPTIONS";
            btnOptions.UseVisualStyleBackColor = false;
            btnOptions.Click += btnOptions_Click;

            // ── btnHighScore ───────────────────────────────────────
            btnHighScore.BackColor = System.Drawing.Color.FromArgb(180, 20, 20, 20);
            btnHighScore.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(180, 130, 40);
            btnHighScore.FlatAppearance.BorderSize = 2;
            btnHighScore.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnHighScore.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Bold);
            btnHighScore.ForeColor = System.Drawing.Color.Cyan;
            btnHighScore.Name = "btnHighScore";
            btnHighScore.Size = new System.Drawing.Size(220, 55);
            btnHighScore.TabIndex = 3;
            btnHighScore.Text = "🏆  HIGH SCORE";
            btnHighScore.UseVisualStyleBackColor = false;
            btnHighScore.Click += btnHighScore_Click;

            // ── btnClose ───────────────────────────────────────────
            btnClose.BackColor = System.Drawing.Color.FromArgb(180, 20, 20, 20);
            btnClose.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(180, 60, 60);
            btnClose.FlatAppearance.BorderSize = 2;
            btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnClose.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Bold);
            btnClose.ForeColor = System.Drawing.Color.FromArgb(220, 60, 60);
            btnClose.Name = "btnClose";
            btnClose.Size = new System.Drawing.Size(220, 55);
            btnClose.TabIndex = 4;
            btnClose.Text = "✕  CLOSE";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;

            // ── lblTitle ───────────────────────────────────────────
            lblTitle.Text = "DEAD ZONE SURVIVOR";
            lblTitle.Font = new System.Drawing.Font("Impact", 48F, System.Drawing.FontStyle.Bold);
            lblTitle.ForeColor = System.Drawing.Color.Transparent;
            lblTitle.BackColor = System.Drawing.Color.Transparent;
            lblTitle.AutoSize = true;
            lblTitle.Name = "lblTitle";
            lblTitle.TabIndex = 5;

            lblTitle.Paint += (s, e) => {
                e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                System.Drawing.Drawing2D.GraphicsPath path = new System.Drawing.Drawing2D.GraphicsPath();
                path.AddString(
                    lblTitle.Text,
                    lblTitle.Font.FontFamily,
                    (int)lblTitle.Font.Style,
                    e.Graphics.DpiY * 48F / 72,
                    new System.Drawing.Point(0, 0),
                    System.Drawing.StringFormat.GenericDefault
                );
                e.Graphics.DrawPath(new System.Drawing.Pen(System.Drawing.Color.Black, 6), path);
                using (var brush = new System.Drawing.Drawing2D.LinearGradientBrush(
                    new System.Drawing.Rectangle(0, 0, lblTitle.Width, lblTitle.Height),
                    System.Drawing.Color.White,
                    System.Drawing.Color.White,
                    System.Drawing.Drawing2D.LinearGradientMode.Vertical))
                {
                    e.Graphics.FillPath(brush, path);
                }
            };

            // ── Form1 ──────────────────────────────────────────────
            BackgroundImage = (System.Drawing.Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            ClientSize = new System.Drawing.Size(900, 600);
            Controls.Add(lblTitle);
            Controls.Add(btnStart);
            Controls.Add(btnOptions);
            Controls.Add(btnHighScore);
            Controls.Add(btnClose);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            Name = "Form1";
            Text = "Zombie Shooter";
            WindowState = System.Windows.Forms.FormWindowState.Maximized;

            // Game UserControl
            this.game1 = new Dead_zone_survivor_2.Game();
            this.game1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.game1.Visible = false;
            this.Controls.Add(this.game1);

            // Options UserControl
            this.options1 = new Dead_zone_survivor_2.Options();
            this.options1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.options1.Visible = false;
            this.Controls.Add(this.options1);

            // HighScore UserControl
            this.highScore1 = new Dead_zone_survivor_2.HighScore();
            this.highScore1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.highScore1.Visible = false;
            this.Controls.Add(this.highScore1);

            this.Load += (s, e) => CenterControls();
            this.Resize += (s, e) => CenterControls();

            ResumeLayout(false);
        }

        private void CenterControls()
        {
            int cx = this.ClientSize.Width / 2;

            lblTitle.Left = cx - lblTitle.Width / 2;
            lblTitle.Top = (int)(this.ClientSize.Height * 0.18);

            btnStart.Left = cx - btnStart.Width / 2;
            btnStart.Top = (int)(this.ClientSize.Height * 0.45);

            btnOptions.Left = cx - btnOptions.Width / 2;
            btnOptions.Top = btnStart.Top + 65;

            btnHighScore.Left = cx - btnHighScore.Width / 2;
            btnHighScore.Top = btnOptions.Top + 65;

            btnClose.Left = cx - btnClose.Width / 2;
            btnClose.Top = btnHighScore.Top + 65;
        }

        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Button btnOptions;
        private System.Windows.Forms.Button btnHighScore;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Label lblTitle;
        private Dead_zone_survivor_2.Game game1;
        private Dead_zone_survivor_2.Options options1;
        private Dead_zone_survivor_2.HighScore highScore1;
    }
}