using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Media;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Game_Level_1.FrmLevel1;

namespace Game_Level_1
{
    public partial class frmLevel7 : Form
    {
        private bool moveUp = false;
        private bool moveDown = false;
        private bool moveLeft = false;
        private bool moveRight = false;

        private Point previousPosition;

        private int moveSpeed = 7;
        private Timer movementTimer = new Timer();

       
       
        private int speedX1, speedY1;
        private int speedX2, speedY2;
        private int speedX3, speedY3;
        private int speedX4, speedY4;
        private int speedX5, speedY5;
        public frmLevel7()
        {
            InitializeComponent();


            this.KeyDown += frmLevel7_KeyDown;
            this.KeyUp += frmLevel7_KeyUp;

            movementTimer.Interval = 20; // ~60 FPS
            movementTimer.Tick += MovementTimer_Tick;
            movementTimer.Start();

            speedX1 = 10;
            speedY1 = 10;
            speedX2 = 10;
            speedY2 = 10;
            speedX3 = 10;
            speedY3 = 10;
            speedX4 = 10;
            speedY4 = 10;
            speedX5 = 10;
            speedY5 = 10;

         
        }

        private void frmLevel7_Load(object sender, EventArgs e)
        {
            this.Focus();
            Invalidate();
            this.DoubleBuffered = true;
            UpdateDeathsLabel();
        }
        private void UpdateDeathsLabel()
        {
            lblDeath.Text = $"Deaths: {GameData.deaths}";
        }

        private void picbal10_Click(object sender, EventArgs e)
        {

        }

        private void frmLevel7_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.W:
                case Keys.Up:
                    moveUp = true;
                    break;
                case Keys.S:
                case Keys.Down:
                    moveDown = true;
                    break;
                case Keys.A:
                case Keys.Left:
                    moveLeft = true;
                    break;
                case Keys.D:
                case Keys.Right:
                    moveRight = true;
                    break;
            }
        }

        private void frmLevel7_KeyUp(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.W:
                case Keys.Up:
                    moveUp = false;
                    break;
                case Keys.S:
                case Keys.Down:
                    moveDown = false;
                    break;
                case Keys.A:
                case Keys.Left:
                    moveLeft = false;
                    break;
                case Keys.D:
                case Keys.Right:
                    moveRight = false;
                    break;
            }
        }
        private void MovementTimer_Tick(object sender, EventArgs e)
        {
            previousPosition = Picmoveblock6.Location;

            if (moveUp) Picmoveblock6.Top -= moveSpeed;
            if (moveDown) Picmoveblock6.Top += moveSpeed;
            if (moveLeft) Picmoveblock6.Left -= moveSpeed;
            if (moveRight) Picmoveblock6.Left += moveSpeed;

            if (CheckCollision())
            {
                Picmoveblock6.Location = previousPosition;
            }

            if (Picmoveblock6.Bounds.IntersectsWith(picend.Bounds))
            {
                Openlevel8();
            }

            picbal1.Left += speedX1;
            picbal1.Top += speedY1;

           
            if (picbal1.Left <= 0 || picbal1.Right >= this.ClientSize.Width)
            {
                speedX1 = -speedX1; // Keer de snelheid op de x-as om
            }

            // Controleer botsingen met boven- en onderrand (y-as)
            if (picbal1.Top <= 0 || picbal1.Bottom >= this.ClientSize.Height)
            {
                speedY1 = -speedY1; // Keer de snelheid op de y-as om
            }

            // Beweeg bal 2
            picbal2.Left += speedX2;
            picbal2.Top += speedY2;

            // Controleer botsingen voor bal 2
            if (picbal2.Left <= 0 || picbal2.Right >= this.ClientSize.Width)
            {
                speedX2 = -speedX2; // Keer de snelheid op de x-as om
            }

            // Controleer botsingen met boven- en onderrand (y-as)
            if (picbal2.Top <= 0 || picbal2.Bottom >= this.ClientSize.Height)
            {
                speedY2 = -speedY2; // Keer de snelheid op de y-as om
            }

            picbal3.Left += speedX3;
            picbal3.Top += speedY3;
            picbal4.Left += speedX4;
            picbal4.Top += speedY4;
            picbal5.Left += speedX5;
            picbal5.Top += speedY5;

            if (picbal3.Left <= 0 || picbal3.Right >= this.ClientSize.Width)
            {
                speedX3 = -speedX3; // Keer de snelheid op de x-as om
            }

            // Controleer botsingen met boven- en onderrand (y-as)
            if (picbal3.Top <= 0 || picbal3.Bottom >= this.ClientSize.Height)
            {
                speedY3 = -speedY3; // Keer de snelheid op de y-as om
            }

            if (picbal4.Left <= 0 || picbal4.Right >= this.ClientSize.Width)
            {
                speedX4 = -speedX4; // Keer de snelheid op de x-as om
            }

            // Controleer botsingen met boven- en onderrand (y-as)
            if (picbal4.Top <= 0 || picbal4.Bottom >= this.ClientSize.Height)
            {
                speedY4 = -speedY4; // Keer de snelheid op de y-as om
            }

            if (picbal5.Left <= 0 || picbal5.Right >= this.ClientSize.Width)
            {
                speedX5 = -speedX5; // Keer de snelheid op de x-as om
            }

            // Controleer botsingen met boven- en onderrand (y-as)
            if (picbal5.Top <= 0 || picbal5.Bottom >= this.ClientSize.Height)
            {
                speedY5 = -speedY5; // Keer de snelheid op de y-as om
            }
        }
        private bool CheckCollision()
        {

            if (Picmoveblock6.Bounds.IntersectsWith(picbal1.Bounds) ||
           Picmoveblock6.Bounds.IntersectsWith(picbal2.Bounds) ||
           Picmoveblock6.Bounds.IntersectsWith(picbal3.Bounds) ||
           Picmoveblock6.Bounds.IntersectsWith(picbal4.Bounds) ||
           Picmoveblock6.Bounds.IntersectsWith(picbal5.Bounds))
            {
                openlevel1();

                GameData.deaths++;
                lblDeath.Text = $"Deaths: {GameData.deaths}";
            }

            if (Picmoveblock6.Bounds.IntersectsWith(picbar1.Bounds) ||
    Picmoveblock6.Bounds.IntersectsWith(picbar2.Bounds) ||
    Picmoveblock6.Bounds.IntersectsWith(picbar3.Bounds) ||
    Picmoveblock6.Bounds.IntersectsWith(picbar4.Bounds) ||
      Picmoveblock6.Bounds.IntersectsWith(picside1.Bounds) ||
    Picmoveblock6.Bounds.IntersectsWith(picside2.Bounds))
            {
                return true;
            }
            return false;
        }

        private void Openlevel8()
        {
            movementTimer.Stop();
      
            frmLevel8 level8 = new frmLevel8();
            level8.Show();
            this.Hide();
        }

        private void openlevel1()
        {
            FrmLevel1 level1 = new FrmLevel1();
            level1.Show();
            this.Hide();
            movementTimer.Stop();
        }

    }
}

