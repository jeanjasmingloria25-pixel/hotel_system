
namespace LoginSystem
{
    partial class WelcomeForm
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
            panelMine = new Panel();
            lblSubtitle = new Label();
            picLogo = new PictureBox();
            lblWelcometoOurPlatform = new Label();
            btnGetStarted = new Button();
            pictureBox1 = new PictureBox();
            panelMine.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // panelMine
            // 
            panelMine.BackColor = Color.Transparent;
            panelMine.BackgroundImage = Properties.Resources._0bdb7f097e098d2c0fa2b47fdc86907a;
            panelMine.BorderStyle = BorderStyle.FixedSingle;
            panelMine.Controls.Add(lblSubtitle);
            panelMine.Controls.Add(picLogo);
            panelMine.Controls.Add(lblWelcometoOurPlatform);
            panelMine.Controls.Add(btnGetStarted);
            panelMine.Controls.Add(pictureBox1);
            panelMine.Dock = DockStyle.Fill;
            panelMine.Location = new Point(0, 0);
            panelMine.Name = "panelMine";
            panelMine.Size = new Size(867, 653);
            panelMine.TabIndex = 2;
            panelMine.Paint += panelMine_Paint;
            // 
            // lblSubtitle
            // 
            lblSubtitle.BackColor = Color.Transparent;
            lblSubtitle.ForeColor = Color.Black;
            lblSubtitle.Location = new Point(278, 154);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(317, 24);
            lblSubtitle.TabIndex = 4;
            lblSubtitle.Text = "Your one stop solution for everthing you need";
            // 
            // picLogo
            // 
            picLogo.BackColor = Color.Transparent;
            picLogo.Image = Properties.Resources.notebook;
            picLogo.Location = new Point(397, 41);
            picLogo.Name = "picLogo";
            picLogo.Size = new Size(70, 70);
            picLogo.SizeMode = PictureBoxSizeMode.StretchImage;
            picLogo.TabIndex = 2;
            picLogo.TabStop = false;
            // 
            // lblWelcometoOurPlatform
            // 
            lblWelcometoOurPlatform.BackColor = Color.Transparent;
            lblWelcometoOurPlatform.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblWelcometoOurPlatform.Location = new Point(-1, 94);
            lblWelcometoOurPlatform.Name = "lblWelcometoOurPlatform";
            lblWelcometoOurPlatform.Size = new Size(867, 84);
            lblWelcometoOurPlatform.TabIndex = 3;
            lblWelcometoOurPlatform.Text = "Welcome to Our Platform";
            lblWelcometoOurPlatform.TextAlign = ContentAlignment.MiddleCenter;
            lblWelcometoOurPlatform.Click += lblWelcometoOurPlatform_Click;
            // 
            // btnGetStarted
            // 
            btnGetStarted.BackColor = Color.Transparent;
            btnGetStarted.BackgroundImage = Properties.Resources.background1;
            btnGetStarted.FlatStyle = FlatStyle.Flat;
            btnGetStarted.ForeColor = Color.Black;
            btnGetStarted.Image = Properties.Resources.background2;
            btnGetStarted.Location = new Point(311, 545);
            btnGetStarted.Name = "btnGetStarted";
            btnGetStarted.Size = new Size(303, 50);
            btnGetStarted.TabIndex = 10;
            btnGetStarted.Text = "Get Started";
            btnGetStarted.UseVisualStyleBackColor = false;
            btnGetStarted.Click += btnStart_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.aef0fcc213c7ff2024aebffe3f43d22e;
            pictureBox1.Location = new Point(29, 181);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(789, 439);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 11;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // WelcomeForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(867, 653);
            Controls.Add(panelMine);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "WelcomeForm";
            Text = "Welcome Form";
            panelMine.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            GuestForm guest = new GuestForm();
            guest.Show();
            this.Hide(); // pwede rin Close() kung ayaw mo na bumalik
        }

      
        private void btnGetStarted_Click(object sender, EventArgs e)
        {
            WelcomeForm form = new WelcomeForm();
            form.Show();
            this.Hide(); // optional: itatago yung welcome form
        }

        #endregion

        private Panel panelMine;
        private Label lblSubtitle;
        private Label lblWelcometoOurPlatform;
        private PictureBox picLogo;
        private Button btnGetStarted;
        private PictureBox pictureBox1;
    }
}