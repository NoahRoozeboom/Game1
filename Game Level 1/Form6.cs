using System;
using System.Drawing;
using System.Media;
using System.Windows.Forms;
using static Game_Level_1.FrmLevel1;

namespace Game_Level_1
{

    public partial class frmLevel6 : Form
    {
        private bool moveUp = false;
        private bool moveDown = false;
        private bool moveLeft = false;
        private bool moveRight = false;

        private Point previousPosition;

        private int moveSpeed = 7;
        private Timer movementTimer = new Timer();


        private double angle = 0, angle2 = Math.PI / 2, angle3 = Math.PI, angle4 = 3 * Math.PI / 2;
        private int radius2 = 75, radius3 = 50, radius4 = 25;

        private int draai = 5;
        private int centerx, centery;

        private Timer blinktimer = new Timer();

        private int move = 5;
        public frmLevel6()
        {
            InitializeComponent();
            this.KeyDown += frmLevel6_KeyDown;
            this.KeyUp += frmLevel6_KeyUp;

            movementTimer.Interval = 50; // ~60 FPS
            movementTimer.Tick += MovementTimer_Tick;
            movementTimer.Start();

            centerx = 535;
            centery = 140;

            blinktimer.Interval = 1250;
            blinktimer.Tick += Blinktimer_Tick;
            blinktimer.Start();

        }

        private void frmLevel6_Load(object sender, EventArgs e)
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
        private void picbal18_Click(object sender, EventArgs e)
        {

        }

        private void Blinktimer_Tick(object sender, EventArgs e)
        {
            picbal1.Visible = !picbal1.Visible;
            picbal2.Visible = !picbal2.Visible;
            picbal3.Visible = !picbal3.Visible;
            picbal4.Visible = !picbal4.Visible;
            picbal5.Visible = !picbal5.Visible;
            picbal18.Visible = !picbal18.Visible;
            picbal19.Visible = !picbal19.Visible;
            picbal20.Visible = !picbal20.Visible;
            picbal21.Visible = !picbal21.Visible;
            picbal22.Visible = !picbal22.Visible;

           
        }

        private void frmLevel6_KeyDown(object sender, KeyEventArgs e)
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

        private void frmLevel6_KeyUp(object sender, KeyEventArgs e)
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
            previousPosition = Picmoveblock5.Location;

            if (moveUp) Picmoveblock5.Top -= moveSpeed;
            if (moveDown) Picmoveblock5.Top += moveSpeed;
            if (moveLeft) Picmoveblock5.Left -= moveSpeed;
            if (moveRight) Picmoveblock5.Left += moveSpeed;

            if (CheckCollision())
            {
                Picmoveblock5.Location = previousPosition;
            }
            int x21 = centerx + (int)(radius3 * Math.Cos(angle));
            int y21 = centery + (int)(radius3 * Math.Sin(angle));
            picbal6.Location = new Point(x21, y21);

            int x22 = centerx + (int)(radius2 * Math.Cos(angle));
            int y22 = centery + (int)(radius2 * Math.Sin(angle));
            picbal7.Location = new Point(x22, y22);

            int x23 = centerx + (int)(radius4 * Math.Cos(angle));
            int y23 = centery + (int)(radius4 * Math.Sin(angle));
            picbal8.Location = new Point(x23, y23);

            int x24 = centerx + (int)(radius3 * Math.Cos(angle2));
            int y24 = centery + (int)(radius3 * Math.Sin(angle2));
            picbal9.Location = new Point(x24, y24);

            int x25 = centerx + (int)(radius2 * Math.Cos(angle2));
            int y25 = centery + (int)(radius2 * Math.Sin(angle2));
            picbal10.Location = new Point(x25, y25);

            int x26 = centerx + (int)(radius4 * Math.Cos(angle2));
            int y26 = centery + (int)(radius4 * Math.Sin(angle2));
            picbal11.Location = new Point(x26, y26);

            int x27 = centerx + (int)(radius3 * Math.Cos(angle3));
            int y27 = centery + (int)(radius3 * Math.Sin(angle3));
            picbal12.Location = new Point(x27, y27);

            int x28 = centerx + (int)(radius2 * Math.Cos(angle3));
            int y28 = centery + (int)(radius2 * Math.Sin(angle3));
            picbal13.Location = new Point(x28, y28);

            int x1 = centerx + (int)(radius4 * Math.Cos(angle3));
            int y1 = centery + (int)(radius4 * Math.Sin(angle3));
            picbal14.Location = new Point(x1, y1);

            int x2 = centerx + (int)(radius3 * Math.Cos(angle4));
            int y2 = centery + (int)(radius3 * Math.Sin(angle4));
            picbal15.Location = new Point(x2, y2);

            int x3 = centerx + (int)(radius2 * Math.Cos(angle4));
            int y3 = centery + (int)(radius2 * Math.Sin(angle4));
            picbal16.Location = new Point(x3, y3);

            int x4 = centerx + (int)(radius4 * Math.Cos(angle4));
            int y4 = centery + (int)(radius4 * Math.Sin(angle4));
            picbal17.Location = new Point(x4, y4);

            angle += draai * Math.PI / 180;
            angle2 += draai * Math.PI / 180;
            angle3 += draai * Math.PI / 180;
            angle4 += draai * Math.PI / 180;


            if (angle > 2 * Math.PI) angle -= 2 * Math.PI;
            if (angle2 > 2 * Math.PI) angle2 -= 2 * Math.PI;
            if (angle3 > 2 * Math.PI) angle3 -= 2 * Math.PI;
            if (angle4 > 2 * Math.PI) angle4 -= 2 * Math.PI;

            picbal29.Top -= move;
            picbal30.Top -= move;
            picbal31.Top -= move;
            picbal32.Top -= move;
            picbal33.Top -= move;
            picbal34.Top -= move;

            picbal23.Top += move;
            picbal24.Top += move;
            picbal25.Top += move;
            picbal26.Top += move;
            picbal27.Top += move;
            picbal28.Top += move;

            if (picbal33.Bounds.IntersectsWith(picbar1.Bounds))
            {
                move = -move;
                picbal33.Top -= move;
            }
            else if (picbal33.Bounds.IntersectsWith(picbar4.Bounds))
            {
                move = -move;
                picbal33.Top -= move;
            }

            if (Picmoveblock5.Bounds.IntersectsWith(picend.Bounds))
            { this.Close(); }

            if (Picmoveblock5.Bounds.IntersectsWith(picend.Bounds))
            {

                Openlevel7();
            }
        }



        private bool CheckCollision()
        {



            if (Picmoveblock5.Bounds.IntersectsWith(picbal6.Bounds) ||
                Picmoveblock5.Bounds.IntersectsWith(picbal7.Bounds) ||
                Picmoveblock5.Bounds.IntersectsWith(picbal8.Bounds) ||
                Picmoveblock5.Bounds.IntersectsWith(picbal9.Bounds) ||
                Picmoveblock5.Bounds.IntersectsWith(picbal10.Bounds) ||
                Picmoveblock5.Bounds.IntersectsWith(picbal11.Bounds) ||
                Picmoveblock5.Bounds.IntersectsWith(picbal12.Bounds) ||
                Picmoveblock5.Bounds.IntersectsWith(picbal13.Bounds) ||
                Picmoveblock5.Bounds.IntersectsWith(picbal14.Bounds) ||
                Picmoveblock5.Bounds.IntersectsWith(picbal15.Bounds) ||
                Picmoveblock5.Bounds.IntersectsWith(picbal16.Bounds) ||
                Picmoveblock5.Bounds.IntersectsWith(picbal17.Bounds) ||
                Picmoveblock5.Bounds.IntersectsWith(picbal23.Bounds) ||
                Picmoveblock5.Bounds.IntersectsWith(picbal24.Bounds) ||
                Picmoveblock5.Bounds.IntersectsWith(picbal25.Bounds) ||
                Picmoveblock5.Bounds.IntersectsWith(picbal26.Bounds) ||
                Picmoveblock5.Bounds.IntersectsWith(picbal27.Bounds) ||
                Picmoveblock5.Bounds.IntersectsWith(picbal28.Bounds) ||
                Picmoveblock5.Bounds.IntersectsWith(picbal29.Bounds) ||
                Picmoveblock5.Bounds.IntersectsWith(picbal30.Bounds) ||
                Picmoveblock5.Bounds.IntersectsWith(picbal31.Bounds) ||
                Picmoveblock5.Bounds.IntersectsWith(picbal32.Bounds) ||
                Picmoveblock5.Bounds.IntersectsWith(picbal33.Bounds) ||
                Picmoveblock5.Bounds.IntersectsWith(picbal34.Bounds))
            {

                openlevel1();

                GameData.deaths++;
                lblDeath.Text = $"Deaths: {GameData.deaths}";
            }

            if ((picbal1.Visible && Picmoveblock5.Bounds.IntersectsWith(picbal1.Bounds)) ||
      (picbal2.Visible && Picmoveblock5.Bounds.IntersectsWith(picbal2.Bounds)) ||
      (picbal3.Visible && Picmoveblock5.Bounds.IntersectsWith(picbal3.Bounds)) ||
      (picbal4.Visible && Picmoveblock5.Bounds.IntersectsWith(picbal4.Bounds)) ||
      (picbal5.Visible && Picmoveblock5.Bounds.IntersectsWith(picbal5.Bounds)) ||
      (picbal18.Visible && Picmoveblock5.Bounds.IntersectsWith(picbal18.Bounds)) ||
      (picbal19.Visible && Picmoveblock5.Bounds.IntersectsWith(picbal19.Bounds)) ||
      (picbal20.Visible && Picmoveblock5.Bounds.IntersectsWith(picbal20.Bounds)) ||
      (picbal21.Visible && Picmoveblock5.Bounds.IntersectsWith(picbal21.Bounds)) ||
      (picbal22.Visible && Picmoveblock5.Bounds.IntersectsWith(picbal22.Bounds)))
            {
                openlevel1();

                GameData.deaths++;
                lblDeath.Text = $"Deaths: {GameData.deaths}";
            }

            if (Picmoveblock5.Bounds.IntersectsWith(picbar1.Bounds) ||
                Picmoveblock5.Bounds.IntersectsWith(picbar2.Bounds) ||
                Picmoveblock5.Bounds.IntersectsWith(picbar3.Bounds) ||
                Picmoveblock5.Bounds.IntersectsWith(picbar4.Bounds) ||
                  Picmoveblock5.Bounds.IntersectsWith(picside1.Bounds) ||
                Picmoveblock5.Bounds.IntersectsWith(picside2.Bounds))
            {
                return true;
            }
            return false;
        }

        private void Openlevel7()
        {
           
            movementTimer.Stop();
            blinktimer.Stop();
            frmLevel7 level7 = new frmLevel7();
            level7.Show();
            this.Hide();
        }

        private void openlevel1()
        {
            FrmLevel1 level1 = new FrmLevel1();
            level1.Show();
            this.Hide();
            blinktimer.Stop();
            movementTimer.Stop();
        }
    }
}
