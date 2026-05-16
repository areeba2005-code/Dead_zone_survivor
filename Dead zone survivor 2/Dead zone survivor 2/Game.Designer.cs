namespace Dead_zone_survivor_2
{
    partial class Game
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.PictureBox picPlayer;
        private System.Windows.Forms.Label lblAmmo;
        private System.Windows.Forms.Label lblScore;
        private System.Windows.Forms.Label lblZombies; // Naya Label
        private System.Windows.Forms.Label lblHealthText; // "Health" likhne ke liye
        private System.Windows.Forms.ProgressBar healthBar; // Health bar ke liye

        private void InitializeComponent()
        {
            this.picPlayer = new System.Windows.Forms.PictureBox();
            this.lblAmmo = new System.Windows.Forms.Label();
            this.lblScore = new System.Windows.Forms.Label();
            this.lblZombies = new System.Windows.Forms.Label();
            this.lblHealthText = new System.Windows.Forms.Label();
            this.healthBar = new System.Windows.Forms.ProgressBar();

            ((System.ComponentModel.ISupportInitialize)(this.picPlayer)).BeginInit();
            this.SuspendLayout();

            // --- UI Styling Configuration ---
            System.Drawing.Font topBarFont = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold);
            System.Drawing.Color textColor = System.Drawing.Color.White;

            // Player
            this.picPlayer.Image = global::Dead_zone_survivor_2.Properties.Resources.playerup;
            
            this.picPlayer.Location = new System.Drawing.Point(300, 300);
            this.picPlayer.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            // Player ko zombie jitna chota karne ke liye (50, 50) set karein
            this.picPlayer.Size = new System.Drawing.Size(50, 50);
            this.picPlayer.SizeMode = PictureBoxSizeMode.StretchImage; // Image ko box ke size mein fit karein

            // Grey background hatane ke liye
            this.picPlayer.BackColor = Color.Transparent;

            // Ammo Label with Icon (Bullet image resource folder mein honi chahiye)
            this.lblAmmo.AutoSize = true;
            this.lblAmmo.Font = topBarFont;
            this.lblAmmo.ForeColor = textColor;
            this.lblAmmo.Location = new System.Drawing.Point(20, 15);
            this.lblAmmo.Text = "Ammo : 10";
            // Agar bullet icon hai to ye line uncomment karein:
            // this.lblAmmo.Image = global::Dead_zone_survivor_2.Properties.Resources.bullet_icon; 
            this.lblAmmo.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // Kills / Score Label
            this.lblScore.AutoSize = true;
            this.lblScore.Font = topBarFont;
            this.lblScore.ForeColor = textColor;
            this.lblScore.Location = new System.Drawing.Point(220, 15);
            this.lblScore.Text = "Kills : 0";

            // Zombies Count Label
            this.lblZombies.AutoSize = true;
            this.lblZombies.Font = topBarFont;
            this.lblZombies.ForeColor = textColor;
            this.lblZombies.Location = new System.Drawing.Point(450, 15);
            this.lblZombies.Text = "Zombies : 6";

            // Health Text
            this.lblHealthText.AutoSize = true;
            this.lblHealthText.Font = topBarFont;
            this.lblHealthText.ForeColor = textColor;
            this.lblHealthText.Location = new System.Drawing.Point(750, 15);
            this.lblHealthText.Text = "Health";

            // Health Bar (ProgressBar)
            this.healthBar.Location = new System.Drawing.Point(820, 15);
            this.healthBar.Size = new System.Drawing.Size(150, 20);
            this.healthBar.Value = 100;
            this.healthBar.Style = System.Windows.Forms.ProgressBarStyle.Continuous;
            this.healthBar.ForeColor = System.Drawing.Color.LimeGreen; // Health color

            // Game Control Settings
            this.Controls.Add(this.picPlayer);
            this.Controls.Add(this.lblAmmo);
            this.Controls.Add(this.lblScore);
            this.Controls.Add(this.lblZombies);
            this.Controls.Add(this.lblHealthText);
            this.Controls.Add(this.healthBar);

            this.Size = new System.Drawing.Size(1000, 600);
            this.BackColor = System.Drawing.Color.FromArgb(30, 30, 30); // Darker top area
            this.DoubleBuffered = true;

            ((System.ComponentModel.ISupportInitialize)(this.picPlayer)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}