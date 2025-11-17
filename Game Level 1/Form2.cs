using System;
using System.Drawing;
using System.Media;
using System.Windows.Forms;
using static Game_Level_1.FrmLevel1;

namespace Game_Level_1
{

    public partial class FrmLevel2 : Form
    {

        private Point previousPosition;
        private int moveSpeed = 5;

        private bool moveUp = false;
        private bool moveDown = false;
        private bool moveLeft = false;
        private bool moveRight = false;

        int move = 5;

        private bool hasCollided = false;

        private Timer movementTimer = new Timer();
        public FrmLevel2()
        {
            InitializeComponent();

            this.KeyPreview = true;

            this.KeyDown += FrmLevel2_KeyDown;
            this.KeyUp += FrmLevel2_KeyUp;


            movementTimer.Interval = 40;
            movementTimer.Tick += MovementTimer_Tick;
            movementTimer.Start();

           
        }



        private void FrmLevel2_Load(object sender, EventArgs e)
        {
            this.Focus();

            this.DoubleBuffered = true;
            UpdateDeathsLabel();
            typeof(Form).GetProperty("DoubleBuffered", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
            .SetValue(this, true, null);

            Invalidate();

        }



        private bool CheckCollision()
        {
            // Controleer op botsing met picbars en picsides
            if (Picmoveblock1.Bounds.IntersectsWith(picbar1.Bounds) ||
                Picmoveblock1.Bounds.IntersectsWith(picbar2.Bounds) ||

                Picmoveblock1.Bounds.IntersectsWith(picside1.Bounds) ||
                Picmoveblock1.Bounds.IntersectsWith(picside2.Bounds) ||
                Picmoveblock1.Bounds.IntersectsWith(picside3.Bounds) ||
                Picmoveblock1.Bounds.IntersectsWith(picside4.Bounds))
            {
                return true; // Botsing gedetecteerd
            }

            return false; // Geen botsing

        }

        
        private void MovementTimer_Tick(object sender, EventArgs e)
        {

            previousPosition = Picmoveblock1.Location;

            if (moveUp) Picmoveblock1.Top -= moveSpeed;
            if (moveDown) Picmoveblock1.Top += moveSpeed;
            if (moveLeft) Picmoveblock1.Left -= moveSpeed;
            if (moveRight) Picmoveblock1.Left += moveSpeed;

            if (CheckCollision())
            {
                // Zet het object terug naar de vorige positie als er een botsing is
                Picmoveblock1.Location = previousPosition;
            }



            if (Picmoveblock1.Bounds.IntersectsWith(picbal1.Bounds) ||
        Picmoveblock1.Bounds.IntersectsWith(picbal3.Bounds) ||
        Picmoveblock1.Bounds.IntersectsWith(picbal4.Bounds) ||
        Picmoveblock1.Bounds.IntersectsWith(picbal5.Bounds) ||
        Picmoveblock1.Bounds.IntersectsWith(picbal6.Bounds) ||
        Picmoveblock1.Bounds.IntersectsWith(picbal8.Bounds) ||
        Picmoveblock1.Bounds.IntersectsWith(picbal9.Bounds) ||
        Picmoveblock1.Bounds.IntersectsWith(picbal10.Bounds) ||
        Picmoveblock1.Bounds.IntersectsWith(picbal11.Bounds) ||
        Picmoveblock1.Bounds.IntersectsWith(picbal12.Bounds) ||
        Picmoveblock1.Bounds.IntersectsWith(picbal14.Bounds) ||
        Picmoveblock1.Bounds.IntersectsWith(picbal15.Bounds) ||
        Picmoveblock1.Bounds.IntersectsWith(picbal16.Bounds))
            {
                if (!hasCollided)
                {
                    hasCollided = true; // Botsing registreren

                    openlevel1();
                    GameData.deaths++;
                    lblDeath.Invoke((Action)(() => lblDeath.Text = $"Deaths: {GameData.deaths}"));
                    hasCollided = false; // Botsing resetten na vertraging

                }
            }




            if (Picmoveblock1.Bounds.IntersectsWith(picend.Bounds))
            {
                openlevel3();
            }



            picbal3.Top -= move;
            picbal5.Top -= move;
            picbal8.Top -= move;
            picbal10.Top -= move;
            picbal12.Top -= move;
            picbal15.Top -= move;

            picbal1.Top += move;
            picbal4.Top += move;
            picbal6.Top += move;
            picbal9.Top += move;
            picbal11.Top += move;
            picbal14.Top += move;
            picbal16.Top += move;







            if (picbal3.Bounds.IntersectsWith(picbar2.Bounds))
            {
                move = -move;
                picbal3.Top -= move;
            }
            else if (picbal3.Bounds.IntersectsWith(picbar1.Bounds))
            {
                move = -move;
                picbal3.Top -= move;
            }

            if (IsCollidingWithAnyBall())
            {
                if (!hasCollided)
                {
                    hasCollided = true;

                    GameData.deaths++;
                    lblDeath.Text = $"Deaths: {GameData.deaths}";
                    hasCollided = false;
                }
            }

            if (Picmoveblock1.Bounds.IntersectsWith(picend.Bounds))
            {
                openlevel3();
            }
        }

        private bool IsCollidingWithAnyBall()
        {
            var balls = new PictureBox[] { picbal1, picbal3, picbal4, picbal5, picbal6, picbal8, picbal9, picbal10, picbal11, picbal12, picbal14, picbal15, picbal16 };
            foreach (var ball in balls)
            {
                if (Picmoveblock1.Bounds.IntersectsWith(ball.Bounds))
                {
                    return true;
                }
            }
            return false;
        }


        private void FrmLevel2_KeyDown(object sender, KeyEventArgs e)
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

        private void FrmLevel2_KeyUp(object sender, KeyEventArgs e)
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



        private void Picmoveblock_Click(object sender, EventArgs e)
        {

        }

        private void picbar2_Click(object sender, EventArgs e)
        {

        }

        private void picbar1_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox14_Click(object sender, EventArgs e)
        {

        }

        private void picend_Click(object sender, EventArgs e)
        {

        }

        private bool level3Opened = false;

        private void openlevel3()
        {
            if (!level3Opened)
            {
                level3Opened = true;
                movementTimer.Stop();
                frmlevel3 level3 = new frmlevel3();
                level3.Show();
                this.Hide();
            }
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
