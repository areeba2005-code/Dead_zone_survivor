using System;
using System.Windows.Forms;

namespace ZombieShooter
{
    public partial class Form1 : Form
    {
        public static Form1 instance;

        public Form1()
        {
            InitializeComponent();
            instance = this;
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            game1.Visible = true;
            game1.BringToFront();
            game1.Focus();

            btnStart.Visible = false;
            btnOptions.Visible = false;
            btnHighScore.Visible = false;
            btnClose.Visible = false;
            lblTitle.Visible = false;
        }

        private void btnOptions_Click(object sender, EventArgs e)
        {
            btnStart.Visible = false;
            btnOptions.Visible = false;
            btnHighScore.Visible = false;
            btnClose.Visible = false;
            lblTitle.Visible = false;

            options1.Visible = true;
            options1.BringToFront();
        }

        private void btnHighScore_Click(object sender, EventArgs e)
        {
            btnStart.Visible = false;
            btnOptions.Visible = false;
            btnHighScore.Visible = false;
            btnClose.Visible = false;
            lblTitle.Visible = false;

            highScore1.Visible = true;
            highScore1.BringToFront();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        public void ShowMenu()
        {
            game1.Visible = false;
            options1.Visible = false;
            highScore1.Visible = false;

            foreach (Control c in this.Controls)
                if (c is Dead_zone_survivor_2.GameOver)
                    c.Visible = false;

            btnStart.Visible = true;
            btnOptions.Visible = true;
            btnHighScore.Visible = true;
            btnClose.Visible = true;
            lblTitle.Visible = true;
        }
    }
}