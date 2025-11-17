using System;
using System.Drawing;
using System.Media;
using System.Windows.Forms;
using static Game_Level_1.FrmLevel1;

namespace Game_Level_1
{
    public partial class frmLevel5 : Form
    {

        private bool moveUp = false;
        private bool moveDown = false;
        private bool moveLeft = false;
        private bool moveRight = false;

        private int moveSpeed = 3;
        private Timer movementTimer = new Timer();
        private Timer blinktimer = new Timer();

        private Point previousPosition;

        private int checkpointsVisited = 0;
        public frmLevel5()
        {
            InitializeComponent();
            this.KeyDown += frmLevel5_KeyDown;
            this.KeyUp += frmLevel5_KeyUp;

            movementTimer.Interval = 20; // ~60 FPS
            movementTimer.Tick += MovementTimer_Tick;
            movementTimer.Start();

            blinktimer.Interval = 1000;
            blinktimer.Tick += Blinktimer_Tick;
            blinktimer.Start();
;
        }

        private void Blinktimer_Tick(object sender, EventArgs e)
        {
            picbal1.Visible = !picbal1.Visible;
            picbal2.Visible = !picbal2.Visible;
            picbal3.Visible = !picbal3.Visible;
            picbal4.Visible = !picbal4.Visible;
            picbal5.Visible = !picbal5.Visible;
            picbal6.Visible = !picbal6.Visible;
            picbal7.Visible = !picbal7.Visible;
            picbal8.Visible = !picbal8.Visible;
            picbal9.Visible = !picbal9.Visible;
            picbal10.Visible = !picbal10.Visible;
            picbal11.Visible = !picbal11.Visible;
            picbal12.Visible = !picbal12.Visible;
            picbal13.Visible = !picbal13.Visible;
            picbal14.Visible = !picbal14.Visible;
            picbal15.Visible = !picbal15.Visible;
            picbal16.Visible = !picbal16.Visible;
            picbal17.Visible = !picbal17.Visible;
            picbal18.Visible = !picbal18.Visible;
            picbal19.Visible = !picbal19.Visible;
            picbal20.Visible = !picbal20.Visible;
            picbal21.Visible = !picbal21.Visible;

        }

        private void frmLevel5_Load(object sender, EventArgs e)
        {
            this.Focus();
            this.DoubleBuffered = true;
            Invalidate();
            UpdateDeathsLabel();
        }

        private void UpdateDeathsLabel()
        {
            lblDeath.Text = $"Deaths: {GameData.deaths}";
        }
        private void pictureBox15_Click(object sender, EventArgs e)
        {

        }

        private void frmLevel5_KeyDown(object sender, KeyEventArgs e)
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

        private void frmLevel5_KeyUp(object sender, KeyEventArgs e)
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

        private void CheckPlaceProgress()
        {
            // Controleer welke plek als volgende bereikt moet worden
            if (Picmoveblock4.Bounds.IntersectsWith(piccheckpoint1.Bounds) && !piccheckpoint1.BackColor.Equals(Color.Green))
            {
                piccheckpoint1.BackColor = Color.Green;
                checkpointsVisited++;  // Verhoog de teller
            }

            if (Picmoveblock4.Bounds.IntersectsWith(piccheckpoint2.Bounds) && !piccheckpoint2.BackColor.Equals(Color.Green))
            {
                piccheckpoint2.BackColor = Color.Green;
                checkpointsVisited++;
            }

            if (Picmoveblock4.Bounds.IntersectsWith(piccheckpoint3.Bounds) && !piccheckpoint3.BackColor.Equals(Color.Green))
            {
                checkpointsVisited++;
            }

            if (Picmoveblock4.Bounds.IntersectsWith(piccheckpoint4.Bounds) && !piccheckpoint4.BackColor.Equals(Color.Green))
            {
                checkpointsVisited++;
            }
        }

        private void MovementTimer_Tick(object sender, EventArgs e)
        {
            previousPosition = Picmoveblock4.Location;

            if (moveUp) Picmoveblock4.Top -= moveSpeed;
            if (moveDown) Picmoveblock4.Top += moveSpeed;
            if (moveLeft) Picmoveblock4.Left -= moveSpeed;
            if (moveRight) Picmoveblock4.Left += moveSpeed;

            if (CheckCollision())
            {
                Picmoveblock4.Location = previousPosition;
            }

            CheckPlaceProgress();

            if (checkpointsVisited >= 4 && Picmoveblock4.Bounds.IntersectsWith(picend.Bounds))
            {
                Openlevel6(); // Open level 6 alleen als alle checkpoints voltooid zijn
            }
            else if (Picmoveblock4.Bounds.IntersectsWith(picend.Bounds))
            {
                Picmoveblock4.Location = new Point(105, 100); // Reset als de speler te vroeg bij het eindpunt komt

            }


        }

        private bool CheckCollision()
        {


            if ((picbal1.Visible && Picmoveblock4.Bounds.IntersectsWith(picbal1.Bounds)) ||
(picbal2.Visible && Picmoveblock4.Bounds.IntersectsWith(picbal2.Bounds)) ||
(picbal3.Visible && Picmoveblock4.Bounds.IntersectsWith(picbal3.Bounds)) ||
(picbal4.Visible && Picmoveblock4.Bounds.IntersectsWith(picbal4.Bounds)) ||
(picbal5.Visible && Picmoveblock4.Bounds.IntersectsWith(picbal5.Bounds)) ||
(picbal6.Visible && Picmoveblock4.Bounds.IntersectsWith(picbal6.Bounds)) ||
(picbal7.Visible && Picmoveblock4.Bounds.IntersectsWith(picbal7.Bounds)) ||
(picbal8.Visible && Picmoveblock4.Bounds.IntersectsWith(picbal8.Bounds)) ||
(picbal9.Visible && Picmoveblock4.Bounds.IntersectsWith(picbal9.Bounds)) ||
(picbal10.Visible && Picmoveblock4.Bounds.IntersectsWith(picbal10.Bounds)) ||
(picbal11.Visible && Picmoveblock4.Bounds.IntersectsWith(picbal11.Bounds)) ||
(picbal12.Visible && Picmoveblock4.Bounds.IntersectsWith(picbal12.Bounds)) ||
(picbal13.Visible && Picmoveblock4.Bounds.IntersectsWith(picbal13.Bounds)) ||
(picbal14.Visible && Picmoveblock4.Bounds.IntersectsWith(picbal14.Bounds)) ||
(picbal15.Visible && Picmoveblock4.Bounds.IntersectsWith(picbal15.Bounds)) ||
(picbal16.Visible && Picmoveblock4.Bounds.IntersectsWith(picbal16.Bounds)) ||
(picbal17.Visible && Picmoveblock4.Bounds.IntersectsWith(picbal17.Bounds)) ||
(picbal18.Visible && Picmoveblock4.Bounds.IntersectsWith(picbal18.Bounds)) ||
(picbal19.Visible && Picmoveblock4.Bounds.IntersectsWith(picbal19.Bounds)) ||
(picbal20.Visible && Picmoveblock4.Bounds.IntersectsWith(picbal20.Bounds)) ||
(picbal21.Visible && Picmoveblock4.Bounds.IntersectsWith(picbal21.Bounds)))
            {

                openlevel1();

                GameData.deaths++;
                lblDeath.Text = $"Deaths: {GameData.deaths}";
            }

            if (Picmoveblock4.Bounds.IntersectsWith(picbar1.Bounds) ||
                Picmoveblock4.Bounds.IntersectsWith(picbar2.Bounds) ||
                Picmoveblock4.Bounds.IntersectsWith(picbar3.Bounds) ||
                Picmoveblock4.Bounds.IntersectsWith(picbar4.Bounds) ||
                Picmoveblock4.Bounds.IntersectsWith(picbar5.Bounds) ||
                Picmoveblock4.Bounds.IntersectsWith(picbar6.Bounds) ||
                Picmoveblock4.Bounds.IntersectsWith(picbar7.Bounds) ||
                Picmoveblock4.Bounds.IntersectsWith(picbar8.Bounds) ||
                Picmoveblock4.Bounds.IntersectsWith(picbar9.Bounds) ||
                Picmoveblock4.Bounds.IntersectsWith(picside1.Bounds) ||
                Picmoveblock4.Bounds.IntersectsWith(picside2.Bounds) ||
                Picmoveblock4.Bounds.IntersectsWith(picside3.Bounds) ||
                Picmoveblock4.Bounds.IntersectsWith(picside4.Bounds) ||
                Picmoveblock4.Bounds.IntersectsWith(picside5.Bounds) ||
                Picmoveblock4.Bounds.IntersectsWith(picside6.Bounds) ||
                    Picmoveblock4.Bounds.IntersectsWith(picside7.Bounds) ||
                    Picmoveblock4.Bounds.IntersectsWith(picside8.Bounds) ||
                    Picmoveblock4.Bounds.IntersectsWith(picside9.Bounds) ||
                    Picmoveblock4.Bounds.IntersectsWith(picside10.Bounds) ||
                    Picmoveblock4.Bounds.IntersectsWith(picside11.Bounds) ||
                    Picmoveblock4.Bounds.IntersectsWith(picside12.Bounds) ||
                    Picmoveblock4.Bounds.IntersectsWith(picside13.Bounds) ||
                    Picmoveblock4.Bounds.IntersectsWith(picside14.Bounds) ||
                    Picmoveblock4.Bounds.IntersectsWith(picside15.Bounds) ||
                    Picmoveblock4.Bounds.IntersectsWith(picside16.Bounds) ||
                    Picmoveblock4.Bounds.IntersectsWith(picside17.Bounds))
            {
                return true; // Botsing gedetecteerd
            }

            return false; // Geen botsing



        }


        private void Openlevel6()
        {
            movementTimer.Stop();
            blinktimer.Stop();
            frmLevel6 level6 = new frmLevel6();
            level6.Show();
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
