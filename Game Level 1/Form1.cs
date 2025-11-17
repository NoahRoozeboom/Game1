using System;
using System.Drawing;
using System.Windows.Forms;
using System.Media;
using System.IO;


namespace Game_Level_1
{

    public partial class FrmLevel1 : Form
    {


        private Point previousPosition;
        private int moveSpeed = 6;

        private bool moveUp = false;
        private bool moveDown = false;
        private bool moveLeft = false;
        private bool moveRight = false;


        private Timer movementTimer = new Timer();

        public FrmLevel1()
        {

            InitializeComponent();
            this.KeyPreview = true;
            this.KeyDown += new KeyEventHandler(FrmLevel_KeyDown);

            movementTimer.Interval = 20; // ~60 FPS
            movementTimer.Tick += MovementTimer_Tick;
            movementTimer.Start();

           


        }
        public static class GameData
        {
            public static int deaths { get; set; } = 0;
        }

      

        private void Form1_Load(object sender, EventArgs e)
        {
            Invalidate();
            this.DoubleBuffered = true;
            this.KeyPreview = true;

            this.KeyDown += FrmLevel_KeyDown;
            this.KeyUp += FrmLevel_KeyUp;
         
        }

        private bool CheckCollision()
        {
            // Controleer op botsing met picbars en picsides
            if (Picmoveblock.Bounds.IntersectsWith(picbardown2.Bounds) ||
                Picmoveblock.Bounds.IntersectsWith(picbardown3.Bounds) ||
                Picmoveblock.Bounds.IntersectsWith(picbardown4.Bounds) ||
                Picmoveblock.Bounds.IntersectsWith(picbarup1.Bounds) ||
                Picmoveblock.Bounds.IntersectsWith(picbarup2.Bounds) ||
                Picmoveblock.Bounds.IntersectsWith(picbarup3.Bounds) ||
                Picmoveblock.Bounds.IntersectsWith(picbar1.Bounds) ||
                Picmoveblock.Bounds.IntersectsWith(picbar2.Bounds) ||
                Picmoveblock.Bounds.IntersectsWith(picbar3.Bounds) ||
               Picmoveblock.Bounds.IntersectsWith(picbar5.Bounds) ||
                Picmoveblock.Bounds.IntersectsWith(picbar6.Bounds) ||
                Picmoveblock.Bounds.IntersectsWith(picbegin.Bounds) ||
                Picmoveblock.Bounds.IntersectsWith(picbarback2.Bounds) ||
                Picmoveblock.Bounds.IntersectsWith(picbar3.Bounds))
            {
                return true; // Botsing gedetecteerd
            }

            return false; // Geen botsing
        }


        private void FrmLevel_KeyDown(object sender, KeyEventArgs e)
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

        private void FrmLevel_KeyUp(object sender, KeyEventArgs e)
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

        private void GameTimer_Tick(object sender, EventArgs e)
        {
          Random RND = new Random();






            picbal1.Top += 14;
            picbal2.Top += 14;
            picbal3.Top += 14;
            picbal4.Top += 14;
            picbal6.Top += 14;
            picbal7.Top += 14;
            picbal8.Top += 14;
            picbal9.Top += 14;
            picbal10.Top += 14;
            picbal11.Top += 14;
            picbal12.Top += 14;




            if (picbal1.Bottom > 200)
            {
                picbal1.Top = RND.Next(10, 20);
            }

            if (picbal2.Bottom > 500)
            {
                picbal2.Top = RND.Next(10, 50);
            }

            if (picbal3.Bottom > 500)
            {
                picbal3.Top = RND.Next(10, 50);
            }

            if (picbal4.Bottom > 500)
            {
                picbal4.Top = RND.Next(10, 50);
            }


            if (picbal6.Bottom > 500)
            {
                picbal6.Top = RND.Next(10, 50);
            }

            if (picbal7.Bottom > 500)
            {
                picbal7.Top = RND.Next(10, 50);
            }

            if (picbal8.Bottom > 500)
            {
                picbal8.Top = RND.Next(10, 50);
            }

            if (picbal9.Bottom > 500)
            {
                picbal9.Top = RND.Next(10, 50);
            }

            if (picbal10.Bottom > 500)
            {
                picbal10.Top = RND.Next(10, 50);
            }

            if (picbal11.Bottom > 500)
            {
                picbal11.Top = RND.Next(10, 50);
            }

            if (picbal12.Bottom > 500)
            {
                picbal12.Top = RND.Next(10, 50);
            }


            lblDeath.Text = $"Deaths: {GameData.deaths}";

        }

        private void MovementTimer_Tick(object sender, EventArgs e)
        {
            previousPosition = Picmoveblock.Location;

            if (moveUp) Picmoveblock.Top -= moveSpeed;
            if (moveDown) Picmoveblock.Top += moveSpeed;
            if (moveLeft) Picmoveblock.Left -= moveSpeed;
            if (moveRight) Picmoveblock.Left += moveSpeed;

            if (CheckCollision())
            {
                // Zet het object terug naar de vorige positie als er een botsing is
                Picmoveblock.Location = previousPosition;
            }



            if (Picmoveblock.Bounds.IntersectsWith(picbal1.Bounds) ||
                Picmoveblock.Bounds.IntersectsWith(picbal2.Bounds) ||
                Picmoveblock.Bounds.IntersectsWith(picbal3.Bounds) ||
                Picmoveblock.Bounds.IntersectsWith(picbal4.Bounds) ||
                Picmoveblock.Bounds.IntersectsWith(picbal6.Bounds) ||
                Picmoveblock.Bounds.IntersectsWith(picbal7.Bounds) ||
                Picmoveblock.Bounds.IntersectsWith(picbal8.Bounds) ||
                Picmoveblock.Bounds.IntersectsWith(picbal9.Bounds) ||
                Picmoveblock.Bounds.IntersectsWith(picbal10.Bounds) ||
                Picmoveblock.Bounds.IntersectsWith(picbal11.Bounds) ||
                Picmoveblock.Bounds.IntersectsWith(picbal12.Bounds))
            {
                Picmoveblock.Location = new Point(125, 90);
                GameData.deaths++;
                lblDeath.Text = $"Deaths: {GameData.deaths}";
            }



            if (Picmoveblock.Bounds.IntersectsWith(picend.Bounds))
            {
                movementTimer.Stop();
                GameTimer.Stop();
                OpenLevel2();
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
        private void OpenLevel2()
        {

            FrmLevel2 level2 = new FrmLevel2();
            level2.Show();
            this.Hide();

        }

        private void picbal7_Click(object sender, EventArgs e)
        {

        }


    }
}
