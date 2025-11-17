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
    public partial class frmLevel8 : Form
    {
        private bool moveUp = false;
        private bool moveDown = false;
        private bool moveLeft = false;
        private bool moveRight = false;

        private Point previousPosition;

        private int moveSpeed = 7;
        private Timer movementTimer = new Timer();
        private Timer sticktimer = new Timer();
        private Timer baltimer = new Timer();

        private bool visible = false;

        private int move = 8;

        private int Moveup = 8;


        public frmLevel8()
        {
            InitializeComponent();

            this.KeyDown += frmLevel8_KeyDown;
            this.KeyUp += frmLevel8_KeyUp;

            movementTimer.Interval = 20; // ~60 FPS
            movementTimer.Tick += MovementTimer_Tick;
            movementTimer.Start();

           sticktimer.Interval = 20;
            sticktimer.Tick += Sticktimer_Tick;

            baltimer.Interval = 20;
            baltimer.Tick += Baltimer_Tick;
         
        }

        private void Baltimer_Tick(object sender, EventArgs e)
        {
            Picmoveblock7.Top += 4;

            if (Picmoveblock7.Bottom > 500)
            {
                Openlevel1();
            }
        }

        private void Sticktimer_Tick(object sender, EventArgs e)
        {
            if (visible == true)
            {
               
                picmovestick.Top += 4;

                if (picmovestick.Bounds.IntersectsWith(Picmoveblock7.Bounds))
                {
                    sticktimer.Stop();
                    baltimer.Start();
                }
            }
        }

        private void frmLevel8_Load(object sender, EventArgs e)
        {
            this.Focus();
            Invalidate();
            UpdateDeathsLabel();
            this.DoubleBuffered = true;
        }

        private void frmLevel8_KeyDown(object sender, KeyEventArgs e)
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

        private void frmLevel8_KeyUp(object sender, KeyEventArgs e)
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
            previousPosition = Picmoveblock7.Location;

            if (moveUp) Picmoveblock7.Top -= moveSpeed;
            if (moveDown) Picmoveblock7.Top += moveSpeed;
            if (moveLeft) Picmoveblock7.Left -= moveSpeed;
            if (moveRight) Picmoveblock7.Left += moveSpeed;

            if (CheckCollision())
            {
                Picmoveblock7.Location = previousPosition;
            }

            picmovestick.Visible = false;
            if (Picmoveblock7.Bounds.IntersectsWith(picside3.Bounds))
            {
              visible = true;
              sticktimer.Start();
              movementTimer.Stop();
            }
            if (visible == true)
            {
                picmovestick.Visible = true;
            }

            picbal1.Left += move;
            picbal2.Left += move;
            picbal3.Left += move;
            picbal4.Left += move;
            picbal5.Left += move;

            if (picbal6.Bounds.IntersectsWith(picbar1.Bounds))
            {
                Moveup = -Moveup;

            }
            else if (picbal6.Bounds.IntersectsWith(picbar2.Bounds))
            {
                Moveup = -Moveup;

            }

            picbal6.Top += Moveup;
            picbal7.Top += Moveup;
            picbal8.Top += Moveup;
            picbal9.Top += Moveup;
            picbal10.Top += Moveup;
            picbal11.Top += Moveup;

            if (picbal3.Bounds.IntersectsWith(picside4.Bounds))
            {
                move = -move;
              
            }
            else if (picbal3.Bounds.IntersectsWith(picside2.Bounds))
            {
                move = -move;
               
            }

      

        }
        
        private bool CheckCollision()
        {
            if (Picmoveblock7.Bounds.IntersectsWith(picbal1.Bounds) ||
            Picmoveblock7.Bounds.IntersectsWith(picbal2.Bounds) ||
            Picmoveblock7.Bounds.IntersectsWith(picbal3.Bounds) ||
            Picmoveblock7.Bounds.IntersectsWith(picbal4.Bounds) ||
             Picmoveblock7.Bounds.IntersectsWith(picbal5.Bounds) ||
            Picmoveblock7.Bounds.IntersectsWith(picbal6.Bounds) ||
            Picmoveblock7.Bounds.IntersectsWith(picbal7.Bounds) ||
            Picmoveblock7.Bounds.IntersectsWith(picbal8.Bounds) ||
            Picmoveblock7.Bounds.IntersectsWith(picbal9.Bounds) ||
            Picmoveblock7.Bounds.IntersectsWith(picbal10.Bounds) ||
            Picmoveblock7.Bounds.IntersectsWith(picbal11.Bounds))
            {
                openlevel1();
                GameData.deaths++;
                lblDeath.Text = $"Deaths: {GameData.deaths}";
            }

            if (Picmoveblock7.Bounds.IntersectsWith(picbar1.Bounds) ||
   Picmoveblock7.Bounds.IntersectsWith(picbar2.Bounds) ||
   Picmoveblock7.Bounds.IntersectsWith(picbar3.Bounds) ||
     Picmoveblock7.Bounds.IntersectsWith(picside1.Bounds) ||
   Picmoveblock7.Bounds.IntersectsWith(picside2.Bounds))
            {
                return true;
            }
            return false;

          
        }

        private void UpdateDeathsLabel()
        {
            lblDeath.Text = $"Deaths: {GameData.deaths}";
        }

        private void Openlevel1()
        {
            baltimer.Stop();
            FrmLevel1 level1 = new FrmLevel1();
            level1.Show();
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
