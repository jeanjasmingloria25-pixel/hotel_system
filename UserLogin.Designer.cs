namespace LoginSystem
{
    partial class UserLogin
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
            panelCard = new Panel();
            linkSignup = new LinkLabel();
            lblSignup = new Label();
            btnLogin = new Button();
            txtPassword = new TextBox();
            lblPassword = new Label();
            txtEmail = new TextBox();
            lblEmail = new Label();
            lblSubtitle = new Label();
            lblWelcomeBack = new Label();
            picUser = new PictureBox();
            panelCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picUser).BeginInit();
            SuspendLayout();
            // 
            // panelCard
            // 
            panelCard.BackColor = Color.LavenderBlush;
            panelCard.BackgroundImage = Properties.Resources.e5ef0ab7d2b45522a97825c4b47cb63a2;
            panelCard.Controls.Add(linkSignup);
            panelCard.Controls.Add(lblSignup);
            panelCard.Controls.Add(btnLogin);
            panelCard.Controls.Add(txtPassword);
            panelCard.Controls.Add(lblPassword);
            panelCard.Controls.Add(txtEmail);
            panelCard.Controls.Add(lblEmail);
            panelCard.Controls.Add(lblSubtitle);
            panelCard.Controls.Add(lblWelcomeBack);
            panelCard.Controls.Add(picUser);
            panelCard.Location = new Point(12, 29);
            panelCard.Name = "panelCard";
            panelCard.Size = new Size(350, 600);
            panelCard.TabIndex = 1;
            panelCard.Paint += panelCard_Paint;
            // 
            // linkSignup
            // 
            linkSignup.AutoSize = true;
            linkSignup.BackColor = Color.Transparent;
            linkSignup.Location = new Point(216, 434);
            linkSignup.Name = "linkSignup";
            linkSignup.Size = new Size(59, 20);
            linkSignup.TabIndex = 13;
            linkSignup.TabStop = true;
            linkSignup.Text = "Sign up";
            linkSignup.LinkClicked += linkSignup_LinkClicked;
            // 
            // lblSignup
            // 
            lblSignup.BackColor = Color.Transparent;
            lblSignup.Location = new Point(50, 434);
            lblSignup.Name = "lblSignup";
            lblSignup.Size = new Size(171, 34);
            lblSignup.TabIndex = 11;
            lblSignup.Text = "Don't have an Account?";
            lblSignup.Click += lblSignup_Click;
            // 
            // btnLogin
            // 
            btnLogin.BackColor = Color.Blue;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.ForeColor = Color.White;
            btnLogin.Image = Properties.Resources.picture2;
            btnLogin.Location = new Point(50, 353);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(261, 40);
            btnLogin.TabIndex = 9;
            btnLogin.Text = "Login";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click;
            // 
            // txtPassword
            // 
            txtPassword.BackColor = Color.Honeydew;
            txtPassword.Location = new Point(50, 296);
            txtPassword.Name = "txtPassword";
            txtPassword.PlaceholderText = "Enter your password";
            txtPassword.Size = new Size(261, 27);
            txtPassword.TabIndex = 8;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.BackColor = Color.Transparent;
            lblPassword.Location = new Point(22, 257);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(70, 20);
            lblPassword.TabIndex = 7;
            lblPassword.Text = "Password";
            // 
            // txtEmail
            // 
            txtEmail.BackColor = Color.Honeydew;
            txtEmail.Location = new Point(50, 216);
            txtEmail.Name = "txtEmail";
            txtEmail.PlaceholderText = "Enter your email";
            txtEmail.Size = new Size(261, 27);
            txtEmail.TabIndex = 6;
            txtEmail.TextChanged += txtEmail_TextChanged;
            // 
            // lblEmail
            // 
            lblEmail.BackColor = Color.Transparent;
            lblEmail.Location = new Point(22, 184);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(46, 29);
            lblEmail.TabIndex = 5;
            lblEmail.Text = "Email";
            lblEmail.Click += lblEmail_Click;
            // 
            // lblSubtitle
            // 
            lblSubtitle.BackColor = Color.Transparent;
            lblSubtitle.ForeColor = Color.DimGray;
            lblSubtitle.Location = new Point(84, 138);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(208, 20);
            lblSubtitle.TabIndex = 4;
            lblSubtitle.Text = "Login to your User Account";
            lblSubtitle.Click += lblSubtext_Click;
            // 
            // lblWelcomeBack
            // 
            lblWelcomeBack.BackColor = Color.Transparent;
            lblWelcomeBack.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblWelcomeBack.Location = new Point(50, 93);
            lblWelcomeBack.Name = "lblWelcomeBack";
            lblWelcomeBack.Size = new Size(266, 45);
            lblWelcomeBack.TabIndex = 3;
            lblWelcomeBack.Text = "Welcome Back";
            lblWelcomeBack.TextAlign = ContentAlignment.MiddleCenter;
            lblWelcomeBack.Click += label1_Click;
            // 
            // picUser
            // 
            picUser.BackColor = Color.Transparent;
            picUser.Image = Properties.Resources.contact;
            picUser.Location = new Point(138, 20);
            picUser.Name = "picUser";
            picUser.Size = new Size(70, 70);
            picUser.SizeMode = PictureBoxSizeMode.StretchImage;
            picUser.TabIndex = 2;
            picUser.TabStop = false;
            picUser.Click += pictureBox1_Click;
            // 
            // UserLogin
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(382, 653);
            Controls.Add(panelCard);
            Name = "UserLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "User Login";
            Load += UserLogin_Load;
            panelCard.ResumeLayout(false);
            panelCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picUser).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelCard;
        private PictureBox picUser;
        private Label lblWelcomeBack;
        private Label lblSubtitle;
        private Label lblEmail;
        private TextBox txtEmail;
        private Label lblPassword;
        private TextBox txtPassword;
        private Button btnLogin;
        private Label lblSignup;
        private LinkLabel linkSignup;
    }
}