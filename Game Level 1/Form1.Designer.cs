using System.Drawing;

namespace Game_Level_1
{
    partial class FrmLevel1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmLevel1));
            this.Picmoveblock = new System.Windows.Forms.PictureBox();
            this.lblDeath = new System.Windows.Forms.Label();
            this.LBLlevel = new System.Windows.Forms.Label();
            this.picbardown2 = new System.Windows.Forms.PictureBox();
            this.picbegin = new System.Windows.Forms.PictureBox();
            this.picbar2 = new System.Windows.Forms.PictureBox();
            this.picbar1 = new System.Windows.Forms.PictureBox();
            this.picbar3 = new System.Windows.Forms.PictureBox();
            this.picbarup1 = new System.Windows.Forms.PictureBox();
            this.picbardown3 = new System.Windows.Forms.PictureBox();
            this.picbar6 = new System.Windows.Forms.PictureBox();
            this.picbardown4 = new System.Windows.Forms.PictureBox();
            this.picbarback2 = new System.Windows.Forms.PictureBox();
            this.picbarup2 = new System.Windows.Forms.PictureBox();
            this.picbar5 = new System.Windows.Forms.PictureBox();
            this.picbarup3 = new System.Windows.Forms.PictureBox();
            this.picbarback3 = new System.Windows.Forms.PictureBox();
            this.GameTimer = new System.Windows.Forms.Timer(this.components);
            this.picbal1 = new System.Windows.Forms.PictureBox();
            this.picbal12 = new System.Windows.Forms.PictureBox();
            this.picbal11 = new System.Windows.Forms.PictureBox();
            this.picbal10 = new System.Windows.Forms.PictureBox();
            this.picbal9 = new System.Windows.Forms.PictureBox();
            this.picbal8 = new System.Windows.Forms.PictureBox();
            this.picbal6 = new System.Windows.Forms.PictureBox();
            this.picbal7 = new System.Windows.Forms.PictureBox();
            this.picbal4 = new System.Windows.Forms.PictureBox();
            this.picbal3 = new System.Windows.Forms.PictureBox();
            this.picbal2 = new System.Windows.Forms.PictureBox();
            this.picend = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.Picmoveblock)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picbardown2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picbegin)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picbar2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picbar1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picbar3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picbarup1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picbardown3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picbar6)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picbardown4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picbarback2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picbarup2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picbar5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picbarup3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picbarback3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picbal1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picbal12)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picbal11)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picbal10)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picbal9)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picbal8)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picbal6)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picbal7)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picbal4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picbal3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picbal2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picend)).BeginInit();
            this.SuspendLayout();
            // 
            // Picmoveblock
            // 
            this.Picmoveblock.BackColor = System.Drawing.Color.Transparent;
            this.Picmoveblock.Image = ((System.Drawing.Image)(resources.GetObject("Picmoveblock.Image")));
            this.Picmoveblock.Location = new System.Drawing.Point(149, 110);
            this.Picmoveblock.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Picmoveblock.Name = "Picmoveblock";
            this.Picmoveblock.Size = new System.Drawing.Size(27, 25);
            this.Picmoveblock.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.Picmoveblock.TabIndex = 0;
            this.Picmoveblock.TabStop = false;
            // 
            // lblDeath
            // 
            this.lblDeath.AutoSize = true;
            this.lblDeath.BackColor = System.Drawing.Color.Transparent;
            this.lblDeath.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDeath.Location = new System.Drawing.Point(35, 18);
            this.lblDeath.Name = "lblDeath";
            this.lblDeath.Size = new System.Drawing.Size(96, 25);
            this.lblDeath.TabIndex = 1;
            this.lblDeath.Text = "Deaths: 0";
            // 
            // LBLlevel
            // 
            this.LBLlevel.AutoSize = true;
            this.LBLlevel.BackColor = System.Drawing.Color.Transparent;
            this.LBLlevel.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LBLlevel.Location = new System.Drawing.Point(872, 18);
            this.LBLlevel.Name = "LBLlevel";
            this.LBLlevel.Size = new System.Drawing.Size(74, 25);
            this.LBLlevel.TabIndex = 2;
            this.LBLlevel.Text = "level: 1";
            // 
            // picbardown2
            // 
            this.picbardown2.BackColor = System.Drawing.Color.Transparent;
            this.picbardown2.Image = ((System.Drawing.Image)(resources.GetObject("picbardown2.Image")));
            this.picbardown2.Location = new System.Drawing.Point(325, 140);
            this.picbardown2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.picbardown2.Name = "picbardown2";
            this.picbardown2.Size = new System.Drawing.Size(19, 302);
            this.picbardown2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picbardown2.TabIndex = 4;
            this.picbardown2.TabStop = false;
            // 
            // picbegin
            // 
            this.picbegin.BackColor = System.Drawing.Color.Transparent;
            this.picbegin.Image = ((System.Drawing.Image)(resources.GetObject("picbegin.Image")));
            this.picbegin.Location = new System.Drawing.Point(121, 78);
            this.picbegin.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.picbegin.Name = "picbegin";
            this.picbegin.Size = new System.Drawing.Size(11, 66);
            this.picbegin.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picbegin.TabIndex = 5;
            this.picbegin.TabStop = false;
            // 
            // picbar2
            // 
            this.picbar2.BackColor = System.Drawing.Color.Transparent;
            this.picbar2.Image = ((System.Drawing.Image)(resources.GetObject("picbar2.Image")));
            this.picbar2.Location = new System.Drawing.Point(121, 140);
            this.picbar2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.picbar2.Name = "picbar2";
            this.picbar2.Size = new System.Drawing.Size(221, 10);
            this.picbar2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picbar2.TabIndex = 6;
            this.picbar2.TabStop = false;
            // 
            // picbar1
            // 
            this.picbar1.BackColor = System.Drawing.Color.Transparent;
            this.picbar1.Image = ((System.Drawing.Image)(resources.GetObject("picbar1.Image")));
            this.picbar1.Location = new System.Drawing.Point(121, 71);
            this.picbar1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.picbar1.Name = "picbar1";
            this.picbar1.Size = new System.Drawing.Size(736, 16);
            this.picbar1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picbar1.TabIndex = 7;
            this.picbar1.TabStop = false;
            // 
            // picbar3
            // 
            this.picbar3.BackColor = System.Drawing.Color.Transparent;
            this.picbar3.Image = ((System.Drawing.Image)(resources.GetObject("picbar3.Image")));
            this.picbar3.Location = new System.Drawing.Point(333, 432);
            this.picbar3.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.picbar3.Name = "picbar3";
            this.picbar3.Size = new System.Drawing.Size(524, 17);
            this.picbar3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picbar3.TabIndex = 9;
            this.picbar3.TabStop = false;
            // 
            // picbarup1
            // 
            this.picbarup1.BackColor = System.Drawing.Color.Transparent;
            this.picbarup1.Image = ((System.Drawing.Image)(resources.GetObject("picbarup1.Image")));
            this.picbarup1.Location = new System.Drawing.Point(844, 78);
            this.picbarup1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.picbarup1.Name = "picbarup1";
            this.picbarup1.Size = new System.Drawing.Size(13, 366);
            this.picbarup1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picbarup1.TabIndex = 10;
            this.picbarup1.TabStop = false;
            // 
            // picbardown3
            // 
            this.picbardown3.BackColor = System.Drawing.Color.Transparent;
            this.picbardown3.Image = ((System.Drawing.Image)(resources.GetObject("picbardown3.Image")));
            this.picbardown3.Location = new System.Drawing.Point(399, 78);
            this.picbardown3.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.picbardown3.Name = "picbardown3";
            this.picbardown3.Size = new System.Drawing.Size(16, 306);
            this.picbardown3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picbardown3.TabIndex = 12;
            this.picbardown3.TabStop = false;
            // 
            // picbar6
            // 
            this.picbar6.BackColor = System.Drawing.Color.Transparent;
            this.picbar6.Image = ((System.Drawing.Image)(resources.GetObject("picbar6.Image")));
            this.picbar6.Location = new System.Drawing.Point(399, 370);
            this.picbar6.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.picbar6.Name = "picbar6";
            this.picbar6.Size = new System.Drawing.Size(395, 18);
            this.picbar6.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picbar6.TabIndex = 13;
            this.picbar6.TabStop = false;
            // 
            // picbardown4
            // 
            this.picbardown4.BackColor = System.Drawing.Color.Transparent;
            this.picbardown4.Image = ((System.Drawing.Image)(resources.GetObject("picbardown4.Image")));
            this.picbardown4.Location = new System.Drawing.Point(475, 150);
            this.picbardown4.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.picbardown4.Name = "picbardown4";
            this.picbardown4.Size = new System.Drawing.Size(11, 182);
            this.picbardown4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picbardown4.TabIndex = 15;
            this.picbardown4.TabStop = false;
            // 
            // picbarback2
            // 
            this.picbarback2.BackColor = System.Drawing.Color.Transparent;
            this.picbarback2.Image = ((System.Drawing.Image)(resources.GetObject("picbarback2.Image")));
            this.picbarback2.Location = new System.Drawing.Point(475, 150);
            this.picbarback2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.picbarback2.Name = "picbarback2";
            this.picbarback2.Size = new System.Drawing.Size(319, 10);
            this.picbarback2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picbarback2.TabIndex = 16;
            this.picbarback2.TabStop = false;
            // 
            // picbarup2
            // 
            this.picbarup2.BackColor = System.Drawing.Color.Transparent;
            this.picbarup2.Image = ((System.Drawing.Image)(resources.GetObject("picbarup2.Image")));
            this.picbarup2.Location = new System.Drawing.Point(784, 150);
            this.picbarup2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.picbarup2.Name = "picbarup2";
            this.picbarup2.Size = new System.Drawing.Size(11, 234);
            this.picbarup2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picbarup2.TabIndex = 17;
            this.picbarup2.TabStop = false;
            // 
            // picbar5
            // 
            this.picbar5.BackColor = System.Drawing.Color.Transparent;
            this.picbar5.Image = ((System.Drawing.Image)(resources.GetObject("picbar5.Image")));
            this.picbar5.Location = new System.Drawing.Point(475, 322);
            this.picbar5.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.picbar5.Name = "picbar5";
            this.picbar5.Size = new System.Drawing.Size(237, 10);
            this.picbar5.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picbar5.TabIndex = 18;
            this.picbar5.TabStop = false;
            // 
            // picbarup3
            // 
            this.picbarup3.BackColor = System.Drawing.Color.Transparent;
            this.picbarup3.Image = ((System.Drawing.Image)(resources.GetObject("picbarup3.Image")));
            this.picbarup3.Location = new System.Drawing.Point(701, 242);
            this.picbarup3.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.picbarup3.Name = "picbarup3";
            this.picbarup3.Size = new System.Drawing.Size(11, 90);
            this.picbarup3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picbarup3.TabIndex = 19;
            this.picbarup3.TabStop = false;
            // 
            // picbarback3
            // 
            this.picbarback3.BackColor = System.Drawing.Color.Transparent;
            this.picbarback3.Image = ((System.Drawing.Image)(resources.GetObject("picbarback3.Image")));
            this.picbarback3.Location = new System.Drawing.Point(561, 242);
            this.picbarback3.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.picbarback3.Name = "picbarback3";
            this.picbarback3.Size = new System.Drawing.Size(151, 10);
            this.picbarback3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picbarback3.TabIndex = 20;
            this.picbarback3.TabStop = false;
            // 
            // GameTimer
            // 
            this.GameTimer.Enabled = true;
            this.GameTimer.Tick += new System.EventHandler(this.GameTimer_Tick);
            // 
            // picbal1
            // 
            this.picbal1.BackColor = System.Drawing.Color.Transparent;
            this.picbal1.Image = ((System.Drawing.Image)(resources.GetObject("picbal1.Image")));
            this.picbal1.Location = new System.Drawing.Point(244, 30);
            this.picbal1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.picbal1.Name = "picbal1";
            this.picbal1.Size = new System.Drawing.Size(23, 23);
            this.picbal1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picbal1.TabIndex = 21;
            this.picbal1.TabStop = false;
            // 
            // picbal12
            // 
            this.picbal12.BackColor = System.Drawing.Color.Transparent;
            this.picbal12.Image = ((System.Drawing.Image)(resources.GetObject("picbal12.Image")));
            this.picbal12.Location = new System.Drawing.Point(515, 293);
            this.picbal12.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.picbal12.Name = "picbal12";
            this.picbal12.Size = new System.Drawing.Size(23, 23);
            this.picbal12.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picbal12.TabIndex = 22;
            this.picbal12.TabStop = false;
            // 
            // picbal11
            // 
            this.picbal11.BackColor = System.Drawing.Color.Transparent;
            this.picbal11.Image = ((System.Drawing.Image)(resources.GetObject("picbal11.Image")));
            this.picbal11.Location = new System.Drawing.Point(784, 341);
            this.picbal11.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.picbal11.Name = "picbal11";
            this.picbal11.Size = new System.Drawing.Size(23, 23);
            this.picbal11.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picbal11.TabIndex = 23;
            this.picbal11.TabStop = false;
            // 
            // picbal10
            // 
            this.picbal10.BackColor = System.Drawing.Color.Transparent;
            this.picbal10.Image = ((System.Drawing.Image)(resources.GetObject("picbal10.Image")));
            this.picbal10.Location = new System.Drawing.Point(636, 294);
            this.picbal10.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.picbal10.Name = "picbal10";
            this.picbal10.Size = new System.Drawing.Size(23, 23);
            this.picbal10.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picbal10.TabIndex = 24;
            this.picbal10.TabStop = false;
            // 
            // picbal9
            // 
            this.picbal9.BackColor = System.Drawing.Color.Transparent;
            this.picbal9.Image = ((System.Drawing.Image)(resources.GetObject("picbal9.Image")));
            this.picbal9.Location = new System.Drawing.Point(835, 42);
            this.picbal9.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.picbal9.Name = "picbal9";
            this.picbal9.Size = new System.Drawing.Size(23, 23);
            this.picbal9.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picbal9.TabIndex = 25;
            this.picbal9.TabStop = false;
            // 
            // picbal8
            // 
            this.picbal8.BackColor = System.Drawing.Color.Transparent;
            this.picbal8.Image = ((System.Drawing.Image)(resources.GetObject("picbal8.Image")));
            this.picbal8.Location = new System.Drawing.Point(717, 42);
            this.picbal8.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.picbal8.Name = "picbal8";
            this.picbal8.Size = new System.Drawing.Size(23, 23);
            this.picbal8.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picbal8.TabIndex = 26;
            this.picbal8.TabStop = false;
            // 
            // picbal6
            // 
            this.picbal6.BackColor = System.Drawing.Color.Transparent;
            this.picbal6.Image = ((System.Drawing.Image)(resources.GetObject("picbal6.Image")));
            this.picbal6.Location = new System.Drawing.Point(561, 42);
            this.picbal6.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.picbal6.Name = "picbal6";
            this.picbal6.Size = new System.Drawing.Size(23, 23);
            this.picbal6.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picbal6.TabIndex = 27;
            this.picbal6.TabStop = false;
            // 
            // picbal7
            // 
            this.picbal7.BackColor = System.Drawing.Color.Transparent;
            this.picbal7.Image = ((System.Drawing.Image)(resources.GetObject("picbal7.Image")));
            this.picbal7.Location = new System.Drawing.Point(627, 370);
            this.picbal7.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.picbal7.Name = "picbal7";
            this.picbal7.Size = new System.Drawing.Size(23, 23);
            this.picbal7.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picbal7.TabIndex = 28;
            this.picbal7.TabStop = false;
            this.picbal7.Click += new System.EventHandler(this.picbal7_Click);
            // 
            // picbal4
            // 
            this.picbal4.BackColor = System.Drawing.Color.Transparent;
            this.picbal4.Image = ((System.Drawing.Image)(resources.GetObject("picbal4.Image")));
            this.picbal4.Location = new System.Drawing.Point(445, 206);
            this.picbal4.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.picbal4.Name = "picbal4";
            this.picbal4.Size = new System.Drawing.Size(23, 23);
            this.picbal4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picbal4.TabIndex = 30;
            this.picbal4.TabStop = false;
            // 
            // picbal3
            // 
            this.picbal3.BackColor = System.Drawing.Color.Transparent;
            this.picbal3.Image = ((System.Drawing.Image)(resources.GetObject("picbal3.Image")));
            this.picbal3.Location = new System.Drawing.Point(380, 341);
            this.picbal3.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.picbal3.Name = "picbal3";
            this.picbal3.Size = new System.Drawing.Size(23, 23);
            this.picbal3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picbal3.TabIndex = 31;
            this.picbal3.TabStop = false;
            // 
            // picbal2
            // 
            this.picbal2.BackColor = System.Drawing.Color.Transparent;
            this.picbal2.Image = ((System.Drawing.Image)(resources.GetObject("picbal2.Image")));
            this.picbal2.Location = new System.Drawing.Point(333, 48);
            this.picbal2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.picbal2.Name = "picbal2";
            this.picbal2.Size = new System.Drawing.Size(23, 23);
            this.picbal2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picbal2.TabIndex = 32;
            this.picbal2.TabStop = false;
            // 
            // picend
            // 
            this.picend.Image = ((System.Drawing.Image)(resources.GetObject("picend.Image")));
            this.picend.Location = new System.Drawing.Point(193, 75);
            this.picend.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.picend.Name = "picend";
            this.picend.Size = new System.Drawing.Size(60, 85);
            this.picend.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picend.TabIndex = 33;
            this.picend.TabStop = false;
            this.picend.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // FrmLevel1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(976, 533);
            this.Controls.Add(this.picbal2);
            this.Controls.Add(this.picbal3);
            this.Controls.Add(this.picbal4);
            this.Controls.Add(this.picbal7);
            this.Controls.Add(this.picbal6);
            this.Controls.Add(this.picbal8);
            this.Controls.Add(this.picbal9);
            this.Controls.Add(this.picbal10);
            this.Controls.Add(this.picbal11);
            this.Controls.Add(this.picbal12);
            this.Controls.Add(this.picbal1);
            this.Controls.Add(this.Picmoveblock);
            this.Controls.Add(this.picbarback3);
            this.Controls.Add(this.picbarup3);
            this.Controls.Add(this.picbar5);
            this.Controls.Add(this.picbarup2);
            this.Controls.Add(this.picbarback2);
            this.Controls.Add(this.picbardown4);
            this.Controls.Add(this.picbar6);
            this.Controls.Add(this.picbardown3);
            this.Controls.Add(this.picbarup1);
            this.Controls.Add(this.picbar3);
            this.Controls.Add(this.picbar1);
            this.Controls.Add(this.picbar2);
            this.Controls.Add(this.picbegin);
            this.Controls.Add(this.picbardown2);
            this.Controls.Add(this.LBLlevel);
            this.Controls.Add(this.lblDeath);
            this.Controls.Add(this.picend);
            this.DoubleBuffered = true;
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmLevel1";
            this.Text = "Impoolsible Game";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.Picmoveblock)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picbardown2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picbegin)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picbar2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picbar1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picbar3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picbarup1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picbardown3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picbar6)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picbardown4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picbarback2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picbarup2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picbar5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picbarup3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picbarback3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picbal1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picbal12)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picbal11)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picbal10)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picbal9)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picbal8)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picbal6)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picbal7)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picbal4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picbal3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picbal2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picend)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox Picmoveblock;
        private System.Windows.Forms.Label lblDeath;
        private System.Windows.Forms.Label LBLlevel;
        private System.Windows.Forms.PictureBox picbardown2;
        private System.Windows.Forms.PictureBox picbegin;
        private System.Windows.Forms.PictureBox picbar2;
        private System.Windows.Forms.PictureBox picbar1;
        private System.Windows.Forms.PictureBox picbar3;
        private System.Windows.Forms.PictureBox picbarup1;
        private System.Windows.Forms.PictureBox picbardown3;
        private System.Windows.Forms.PictureBox picbar6;
        private System.Windows.Forms.PictureBox picbardown4;
        private System.Windows.Forms.PictureBox picbarback2;
        private System.Windows.Forms.PictureBox picbarup2;
        private System.Windows.Forms.PictureBox picbar5;
        private System.Windows.Forms.PictureBox picbarup3;
        private System.Windows.Forms.PictureBox picbarback3;
        private System.Windows.Forms.Timer GameTimer;
        private System.Windows.Forms.PictureBox picbal1;
        private System.Windows.Forms.PictureBox picbal12;
        private System.Windows.Forms.PictureBox picbal11;
        private System.Windows.Forms.PictureBox picbal10;
        private System.Windows.Forms.PictureBox picbal9;
        private System.Windows.Forms.PictureBox picbal8;
        private System.Windows.Forms.PictureBox picbal6;
        private System.Windows.Forms.PictureBox picbal7;
        private System.Windows.Forms.PictureBox picbal4;
        private System.Windows.Forms.PictureBox picbal3;
        private System.Windows.Forms.PictureBox picbal2;
        private System.Windows.Forms.PictureBox picend;
    }
}

