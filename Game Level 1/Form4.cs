using System;
using System.Collections.Generic;
using System.Drawing;
using System.Media;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Game_Level_1.FrmLevel1;

namespace Game_Level_1
{
    public partial class frmlevel4 : Form
    {
        private bool moveUp = false;
        private bool moveDown = false;
        private bool moveLeft = false;
        private bool moveRight = false;

       

        private int moveSpeed = 7;
        private Timer movementTimer = new Timer();

        private Timer waveTimer;
        private int time = 0; // Tijd in frames voor de sinusfunctie
        private int gapSize = 80;

        private List<PictureBox> picbalsoneven = new List<PictureBox>(); // Maak een lijst van PictureBox-objecten

        private List<PictureBox> picbalseven = new List<PictureBox>();

        private Point previousPosition;

        public frmlevel4()
        {
            InitializeComponent();
            this.KeyPreview = true;

            movementTimer.Interval = 20; // ~60 FPS
            movementTimer.Tick += MovementTimer_Tick;
            movementTimer.Start();

            this.KeyDown += frmLevel4_KeyDown;
            this.KeyUp += frmLevel4_KeyUp;

      

            waveTimer = new Timer
            {
                Interval = 20 // ~50 frames per seconde
            };
            waveTimer.Tick += WaveTimer_Tick;
            waveTimer.Start();

            picbalsoneven.Add(picbal1);
            picbalsoneven.Add(picbal3);
            picbalsoneven.Add(picbal5);
            picbalsoneven.Add(picbal7);
            picbalsoneven.Add(picbal9);
            picbalsoneven.Add(picbal11);
            picbalsoneven.Add(picbal13);


            picbalseven.Add(picbal2);
            picbalseven.Add(picbal4);
            picbalseven.Add(picbal6);
            picbalseven.Add(picbal8);
            picbalseven.Add(picbal10);
            picbalseven.Add(picbal12);
            picbalseven.Add(picbal14);



        }

        private void frmlevel4_Load(object sender, EventArgs e)
        {
            this.Focus();
            this.DoubleBuffered = true;
            UpdateDeathsLabel();
            Invalidate();


        }

        private void UpdateDeathsLabel()
        {
            lblDeath.Text = $"Deaths: {GameData.deaths}";
        }
        private bool CheckCollision()
        {
            // Controleer op botsing met picbars en picsides
            if (Picmoveblock3.Bounds.IntersectsWith(picbar1.Bounds) ||
                Picmoveblock3.Bounds.IntersectsWith(picbar2.Bounds) ||
                Picmoveblock3.Bounds.IntersectsWith(picside1.Bounds) ||
                Picmoveblock3.Bounds.IntersectsWith(picside2.Bounds) ||
                Picmoveblock3.Bounds.IntersectsWith(picside3.Bounds) ||
                Picmoveblock3.Bounds.IntersectsWith(picside4.Bounds) ||
                Picmoveblock3.Bounds.IntersectsWith(picside5.Bounds) ||
                Picmoveblock3.Bounds.IntersectsWith(picside6.Bounds) ||
                Picmoveblock3.Bounds.IntersectsWith(picside7.Bounds) ||
                Picmoveblock3.Bounds.IntersectsWith(picside8.Bounds) ||
                Picmoveblock3.Bounds.IntersectsWith(picside9.Bounds) ||
                Picmoveblock3.Bounds.IntersectsWith(picside10.Bounds) ||
                Picmoveblock3.Bounds.IntersectsWith(picside11.Bounds) ||
                Picmoveblock3.Bounds.IntersectsWith(picside12.Bounds) ||
                Picmoveblock3.Bounds.IntersectsWith(picside13.Bounds))
            {
                return true; // Botsing gedetecteerd
            }

            return false; // Geen botsing
        }

        private void frmLevel4_KeyDown(object sender, KeyEventArgs e)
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

        private void frmLevel4_KeyUp(object sender, KeyEventArgs e)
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

            previousPosition = Picmoveblock3.Location;

            if (moveUp) Picmoveblock3.Top -= moveSpeed;
            if (moveDown) Picmoveblock3.Top += moveSpeed;
            if (moveLeft) Picmoveblock3.Left -= moveSpeed;
            if (moveRight) Picmoveblock3.Left += moveSpeed;

            if (CheckCollision())
            {
                // Zet het object terug naar de vorige positie als er een botsing is
                Picmoveblock3.Location = previousPosition;
            }



            if (Picmoveblock3.Bounds.IntersectsWith(picbal1.Bounds) ||
                Picmoveblock3.Bounds.IntersectsWith(picbal2.Bounds) ||
                Picmoveblock3.Bounds.IntersectsWith(picbal3.Bounds) ||
                Picmoveblock3.Bounds.IntersectsWith(picbal4.Bounds) ||
                Picmoveblock3.Bounds.IntersectsWith(picbal5.Bounds) ||
                Picmoveblock3.Bounds.IntersectsWith(picbal6.Bounds) ||
                Picmoveblock3.Bounds.IntersectsWith(picbal7.Bounds) ||
                Picmoveblock3.Bounds.IntersectsWith(picbal8.Bounds) ||
                Picmoveblock3.Bounds.IntersectsWith(picbal9.Bounds) ||
                Picmoveblock3.Bounds.IntersectsWith(picbal10.Bounds) ||
                Picmoveblock3.Bounds.IntersectsWith(picbal11.Bounds) ||
                Picmoveblock3.Bounds.IntersectsWith(picbal12.Bounds) ||
                Picmoveblock3.Bounds.IntersectsWith(picbal13.Bounds) ||
                Picmoveblock3.Bounds.IntersectsWith(picbal14.Bounds))
            {

                openlevel1();

                GameData.deaths++;
                lblDeath.Text = $"Deaths: {GameData.deaths}";
            }

            if (Picmoveblock3.Bounds.IntersectsWith(picend.Bounds))
            {

                Openlevel5();
            }


        }




        private void WaveTimer_Tick(object sender, EventArgs e)
        {
            time++;

            // Parameters voor de beweging
            int amplitude = 110; // Hoogte van de beweging
            double frequency = 0.06; // Snelheid van de beweging

            // Bewegingsberekening voor picbal1
            int newY1 = 133 + (int)(amplitude * Math.Sin(frequency * time));

            // picbal2 wordt afgeleid van picbal1, met een vaste opening (gapSize)
            int newY2 = newY1 + picbal1.Height + gapSize;

            // Controleer of de objecten binnen het scherm blijven
            if (newY1 < 0) newY1 = 0;
            if (newY2 + picbal2.Height > this.Height) newY2 = this.Height - picbal2.Height;

            // Werk de locatie van de PictureBox in één keer bij
            UpdatePictureBoxLocations(picbalsoneven, newY1);
            UpdatePictureBoxLocations(picbalseven, newY2);
        }

        private void UpdatePictureBoxLocations(List<PictureBox> picbals, int newY)
        {
            foreach (var picbal in picbals)
            {
                picbal.Location = new Point(picbal.Location.X, newY);
            }
        }



        private void frmlevel4_Paint(object sender, PaintEventArgs e)
        {
            // Hier kun je alles opnieuw tekenen, bijvoorbeeld de ballen
            foreach (var picbal in picbalsoneven)
            {
                picbal.Invalidate(); // Laat de PictureBox opnieuw tekenen als dat nodig is
            }

            foreach (var picbal in picbalseven)
            {
                picbal.Invalidate(); // Zelfde voor de even ballen
            }
        }

        private void Openlevel5()
        {
            movementTimer.Stop();
          
            frmLevel5 level5 = new frmLevel5();
            level5.Show();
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
