using System;
using System.Drawing;
using System.Media;
using System.Windows.Forms;
using static Game_Level_1.FrmLevel1;

namespace Game_Level_1
{
    public partial class frmlevel3 : Form
    {

        private Timer draaitimer;
        private double angle = 0, angle2 = Math.PI / 2, angle3 = Math.PI, angle4 = 3 * Math.PI / 2;
        private int radius = 100, radius2 = 75, radius3 = 50, radius4 = 25, radius5 = 125;

        private Point previousPosition;
        private bool checkpoint = false;

        private bool moveUp = false;
        private bool moveDown = false;
        private bool moveLeft = false;
        private bool moveRight = false;

        private int moveSpeed = 7;
        private Timer movementTimer = new Timer();


        private int centerX, centerY;
        private int draai = 5;
        private int centerx, centery;

        //4 anders
        public frmlevel3()
        {
            InitializeComponent();
            this.KeyPreview = true;

            movementTimer.Interval = 30;
            movementTimer.Tick += MovementTimer_Tick;
            movementTimer.Start();

            this.KeyDown += frmLevel3_KeyDown;
            this.KeyUp += frmLevel3_KeyUp;

         

            draaitimer = new Timer();
            draaitimer.Interval = 50;
            draaitimer.Tick += DraaiTimer_Tick;


            this.Load += frmlevel3_Load;
            centerX = this.ClientSize.Width / 2;
            centerY = this.ClientSize.Height / 2;

            centerx = 560;
            centery = 220;
        }

        private void frmlevel3_Load(object sender, EventArgs e)
        {
            this.Focus();
            draaitimer.Start();
            UpdateDeathsLabel();
            this.DoubleBuffered = true;
            Invalidate();
        }

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= 0x02000000; // WS_EX_COMPOSITED: Vermindert flikkering
                return cp;
            }
        }
        private bool CheckCollision()
        {
            // Controleer op botsing met picbars en picsides
            if (Picmoveblock2.Bounds.IntersectsWith(picbar1.Bounds) ||
                Picmoveblock2.Bounds.IntersectsWith(picbar2.Bounds) ||
                Picmoveblock2.Bounds.IntersectsWith(picbar3.Bounds) ||
                Picmoveblock2.Bounds.IntersectsWith(picbar4.Bounds) ||
                Picmoveblock2.Bounds.IntersectsWith(picside1.Bounds) ||
                Picmoveblock2.Bounds.IntersectsWith(picside2.Bounds) ||
                Picmoveblock2.Bounds.IntersectsWith(picside3.Bounds) ||
                Picmoveblock2.Bounds.IntersectsWith(picside4.Bounds))
            {
                return true; // Botsing gedetecteerd
            }

            return false; // Geen botsing
        }
        private void MovementTimer_Tick(object sender, EventArgs e)
        {
            previousPosition = Picmoveblock2.Location;

            if (moveUp) Picmoveblock2.Top -= moveSpeed;
            if (moveDown) Picmoveblock2.Top += moveSpeed;
            if (moveLeft) Picmoveblock2.Left -= moveSpeed;
            if (moveRight) Picmoveblock2.Left += moveSpeed;

            if (CheckCollision())
            {
                // Zet het object terug naar de vorige positie als er een botsing is
                Picmoveblock2.Location = previousPosition;
            }



            if (Picmoveblock2.Bounds.IntersectsWith(picbal1.Bounds) ||
                Picmoveblock2.Bounds.IntersectsWith(picbal2.Bounds) ||
                Picmoveblock2.Bounds.IntersectsWith(picbal3.Bounds) ||
                Picmoveblock2.Bounds.IntersectsWith(picbal4.Bounds) ||
                Picmoveblock2.Bounds.IntersectsWith(picbal5.Bounds) ||
                Picmoveblock2.Bounds.IntersectsWith(picbal6.Bounds) ||
                Picmoveblock2.Bounds.IntersectsWith(picbal7.Bounds) ||
                Picmoveblock2.Bounds.IntersectsWith(picbal8.Bounds) ||
                Picmoveblock2.Bounds.IntersectsWith(picbal9.Bounds) ||
                Picmoveblock2.Bounds.IntersectsWith(picbal10.Bounds) ||
                Picmoveblock2.Bounds.IntersectsWith(picbal11.Bounds) ||
                Picmoveblock2.Bounds.IntersectsWith(picbal12.Bounds) ||
                Picmoveblock2.Bounds.IntersectsWith(picbal13.Bounds) ||
                Picmoveblock2.Bounds.IntersectsWith(picbal14.Bounds) ||
                Picmoveblock2.Bounds.IntersectsWith(picbal15.Bounds) ||
                Picmoveblock2.Bounds.IntersectsWith(picbal16.Bounds) ||
                Picmoveblock2.Bounds.IntersectsWith(picbal17.Bounds) ||
                Picmoveblock2.Bounds.IntersectsWith(picbal18.Bounds) ||
                Picmoveblock2.Bounds.IntersectsWith(picbal19.Bounds) ||
                Picmoveblock2.Bounds.IntersectsWith(picbal20.Bounds) ||
                Picmoveblock2.Bounds.IntersectsWith(picbal21.Bounds) ||
                Picmoveblock2.Bounds.IntersectsWith(picbal22.Bounds) ||
                Picmoveblock2.Bounds.IntersectsWith(picbal23.Bounds) ||
                Picmoveblock2.Bounds.IntersectsWith(picbal24.Bounds) ||
                Picmoveblock2.Bounds.IntersectsWith(picbal25.Bounds) ||
                Picmoveblock2.Bounds.IntersectsWith(picbal26.Bounds) ||
                Picmoveblock2.Bounds.IntersectsWith(picbal27.Bounds) ||
                Picmoveblock2.Bounds.IntersectsWith(picbal28.Bounds))
            {
                if (checkpoint)
                {
                    Picmoveblock2.Location = new Point(125, 300);
                }
                else
                {
                    openlevel1();
                }
                GameData.deaths++;
                lblDeath.Text = $"Deaths: {GameData.deaths}";
            }



            if (Picmoveblock2.Bounds.IntersectsWith(picend.Bounds))
            {

                Openlevel4();
            }
        }
        private void frmLevel3_KeyDown(object sender, KeyEventArgs e)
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

        private void frmLevel3_KeyUp(object sender, KeyEventArgs e)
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


        private void UpdateDeathsLabel()
        {
            lblDeath.Text = $"Deaths: {GameData.deaths}";
        }

        private void DraaiTimer_Tick(object sender, EventArgs e)
        {

            int x = centerX + (int)(radius * Math.Cos(angle));
            int y = centerY + (int)(radius * Math.Sin(angle));
            picbal1.Location = new Point(x, y);

            int x1 = centerX + (int)(radius2 * Math.Cos(angle));
            int y1 = centerY + (int)(radius2 * Math.Sin(angle));
            picbal2.Location = new Point(x1, y1);

            int x2 = centerX + (int)(radius3 * Math.Cos(angle));
            int y2 = centerY + (int)(radius3 * Math.Sin(angle));
            picbal3.Location = new Point(x2, y2);

            int x3 = centerX + (int)(radius4 * Math.Cos(angle));
            int y3 = centerY + (int)(radius4 * Math.Sin(angle));
            picbal4.Location = new Point(x3, y3);

            int x4 = centerX + (int)(radius5 * Math.Cos(angle));
            int y4 = centerY + (int)(radius5 * Math.Sin(angle));
            picbal5.Location = new Point(x4, y4);


            int x5 = centerX + (int)(radius * Math.Cos(angle2));
            int y5 = centerY + (int)(radius * Math.Sin(angle2));
            picbal6.Location = new Point(x5, y5);

            int x6 = centerX + (int)(radius2 * Math.Cos(angle2));
            int y6 = centerY + (int)(radius2 * Math.Sin(angle2));
            picbal7.Location = new Point(x6, y6);

            int x7 = centerX + (int)(radius3 * Math.Cos(angle2));
            int y7 = centerY + (int)(radius3 * Math.Sin(angle2));
            picbal8.Location = new Point(x7, y7);

            int x8 = centerX + (int)(radius4 * Math.Cos(angle2));
            int y8 = centerY + (int)(radius4 * Math.Sin(angle2));
            picbal9.Location = new Point(x8, y8);

            int x18 = centerX + (int)(radius5 * Math.Cos(angle2));
            int y18 = centerY + (int)(radius5 * Math.Sin(angle2));
            picbal18.Location = new Point(x18, y18);


            int x9 = centerX + (int)(radius * Math.Cos(angle3));
            int y9 = centerY + (int)(radius * Math.Sin(angle3));
            picbal10.Location = new Point(x9, y9);

            int x10 = centerX + (int)(radius2 * Math.Cos(angle3));
            int y10 = centerY + (int)(radius2 * Math.Sin(angle3));
            picbal11.Location = new Point(x10, y10);

            int x11 = centerX + (int)(radius3 * Math.Cos(angle3));
            int y11 = centerY + (int)(radius3 * Math.Sin(angle3));
            picbal12.Location = new Point(x11, y11);

            int x12 = centerX + (int)(radius4 * Math.Cos(angle3));
            int y12 = centerY + (int)(radius4 * Math.Sin(angle3));
            picbal13.Location = new Point(x12, y12);

            int x19 = centerX + (int)(radius5 * Math.Cos(angle3));
            int y19 = centerY + (int)(radius5 * Math.Sin(angle3));
            picbal19.Location = new Point(x19, y19);

            int x13 = centerX + (int)(radius * Math.Cos(angle4));
            int y13 = centerY + (int)(radius * Math.Sin(angle4));
            picbal14.Location = new Point(x13, y13);

            int x14 = centerX + (int)(radius2 * Math.Cos(angle4));
            int y14 = centerY + (int)(radius2 * Math.Sin(angle4));
            picbal15.Location = new Point(x14, y14);

            int x15 = centerX + (int)(radius3 * Math.Cos(angle4));
            int y15 = centerY + (int)(radius3 * Math.Sin(angle4));
            picbal16.Location = new Point(x15, y15);

            int x16 = centerX + (int)(radius4 * Math.Cos(angle4));
            int y16 = centerY + (int)(radius4 * Math.Sin(angle4));
            picbal17.Location = new Point(x16, y16);

            int x20 = centerX + (int)(radius5 * Math.Cos(angle4));
            int y20 = centerY + (int)(radius5 * Math.Sin(angle4));
            picbal20.Location = new Point(x20, y20);

            int x21 = centerx + (int)(radius4 * Math.Cos(angle));
            int y21 = centery + (int)(radius4 * Math.Sin(angle));
            picbal21.Location = new Point(x21, y21);

            int x22 = centerx + (int)(radius3 * Math.Cos(angle));
            int y22 = centery + (int)(radius3 * Math.Sin(angle));
            picbal22.Location = new Point(x22, y22);

            int x23 = centerx + (int)(radius4 * Math.Cos(angle2));
            int y23 = centery + (int)(radius4 * Math.Sin(angle2));
            picbal23.Location = new Point(x23, y23);

            int x24 = centerx + (int)(radius3 * Math.Cos(angle2));
            int y24 = centery + (int)(radius3 * Math.Sin(angle2));
            picbal24.Location = new Point(x24, y24);

            int x25 = centerx + (int)(radius4 * Math.Cos(angle3));
            int y25 = centery + (int)(radius4 * Math.Sin(angle3));
            picbal25.Location = new Point(x25, y25);

            int x26 = centerx + (int)(radius3 * Math.Cos(angle3));
            int y26 = centery + (int)(radius3 * Math.Sin(angle3));
            picbal26.Location = new Point(x26, y26);

            int x27 = centerx + (int)(radius4 * Math.Cos(angle4));
            int y27 = centery + (int)(radius4 * Math.Sin(angle4));
            picbal27.Location = new Point(x27, y27);

            int x28 = centerx + (int)(radius3 * Math.Cos(angle4));
            int y28 = centery + (int)(radius3 * Math.Sin(angle4));
            picbal28.Location = new Point(x28, y28);


            if (Picmoveblock2.Bounds.IntersectsWith(piccheckpoint.Bounds))
            {
                draai = 4;
                checkpoint = true;
            }

            angle += draai * Math.PI / 180;
            angle2 += draai * Math.PI / 180;
            angle3 += draai * Math.PI / 180;
            angle4 += draai * Math.PI / 180;


            if (angle > 2 * Math.PI) angle -= 2 * Math.PI;
            if (angle2 > 2 * Math.PI) angle2 -= 2 * Math.PI;
            if (angle3 > 2 * Math.PI) angle3 -= 2 * Math.PI;
            if (angle4 > 2 * Math.PI) angle4 -= 2 * Math.PI;


        }

        private void Openlevel4()
        {
            movementTimer.Stop();
            draaitimer.Stop();
            frmlevel4 level4 = new frmlevel4();
            level4.Show();
            this.Hide();
        }

        private void openlevel1()
        {
            FrmLevel1 level1 = new FrmLevel1();
            level1.Show();
            this.Hide();
            movementTimer.Stop();
            draaitimer.Stop();
        }

    }
}
