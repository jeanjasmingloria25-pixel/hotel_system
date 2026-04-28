namespace LoginSystem
{
    partial class AdminLogin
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
            btnLogin = new Button();
            txtAdminPass = new TextBox();
            lblPassword = new Label();
            txtEmail = new TextBox();
            lblEmail = new Label();
            lblSubtitle = new Label();
            lblWelcomeAdmin = new Label();
            picUser = new PictureBox();
            panelCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picUser).BeginInit();
            SuspendLayout();
            // 
            // panelCard
            // 
            panelCard.BackColor = Color.LavenderBlush;
            panelCard.BackgroundImage = Properties.Resources.e5ef0ab7d2b45522a97825c4b47cb63a;
            panelCard.Controls.Add(btnLogin);
            panelCard.Controls.Add(txtAdminPass);
            panelCard.Controls.Add(lblPassword);
            panelCard.Controls.Add(txtEmail);
            panelCard.Controls.Add(lblEmail);
            panelCard.Controls.Add(lblSubtitle);
            panelCard.Controls.Add(lblWelcomeAdmin);
            panelCard.Controls.Add(picUser);
            panelCard.Location = new Point(16, 26);
            panelCard.Name = "panelCard";
            panelCard.Size = new Size(350, 600);
            panelCard.TabIndex = 2;
            // 
            // btnLogin
            // 
            btnLogin.BackColor = Color.Blue;
            btnLogin.BackgroundImage = Properties.Resources.pictue1;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.ForeColor = Color.White;
            btnLogin.Image = Properties.Resources.picture1;
            btnLogin.Location = new Point(50, 381);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(261, 40);
            btnLogin.TabIndex = 13;
            btnLogin.Text = "Login";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click_2;
            // 
            // txtAdminPass
            // 
            txtAdminPass.Location = new Point(50, 310);
            txtAdminPass.Name = "txtAdminPass";
            txtAdminPass.PlaceholderText = "Enter your password";
            txtAdminPass.Size = new Size(261, 27);
            txtAdminPass.TabIndex = 8;
            txtAdminPass.UseSystemPasswordChar = true;
            txtAdminPass.TextChanged += txtAdminPass_TextChanged;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.BackColor = Color.Transparent;
            lblPassword.Location = new Point(22, 276);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(70, 20);
            lblPassword.TabIndex = 7;
            lblPassword.Text = "Password";
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(50, 216);
            txtEmail.Name = "txtEmail";
            txtEmail.PlaceholderText = "Enter your email";
            txtEmail.Size = new Size(261, 27);
            txtEmail.TabIndex = 6;
            // 
            // lblEmail
            // 
            lblEmail.BackColor = Color.Transparent;
            lblEmail.Location = new Point(22, 184);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(46, 29);
            lblEmail.TabIndex = 5;
            lblEmail.Text = "Email";
            // 
            // lblSubtitle
            // 
            lblSubtitle.BackColor = Color.Transparent;
            lblSubtitle.ForeColor = Color.DimGray;
            lblSubtitle.Location = new Point(70, 138);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(208, 20);
            lblSubtitle.TabIndex = 4;
            lblSubtitle.Text = "Login to your admin Account";
            // 
            // lblWelcomeAdmin
            // 
            lblWelcomeAdmin.BackColor = Color.Transparent;
            lblWelcomeAdmin.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblWelcomeAdmin.Location = new Point(45, 93);
            lblWelcomeAdmin.Name = "lblWelcomeAdmin";
            lblWelcomeAdmin.Size = new Size(266, 45);
            lblWelcomeAdmin.TabIndex = 3;
            lblWelcomeAdmin.Text = "Welcome Admin";
            lblWelcomeAdmin.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // picUser
            // 
            picUser.BackColor = Color.Transparent;
            picUser.Image = Properties.Resources.admin1;
            picUser.Location = new Point(144, 20);
            picUser.Name = "picUser";
            picUser.Size = new Size(70, 70);
            picUser.SizeMode = PictureBoxSizeMode.StretchImage;
            picUser.TabIndex = 2;
            picUser.TabStop = false;
            // 
            // AdminLogin
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(382, 653);
            Controls.Add(panelCard);
            Name = "AdminLogin";
            Text = "AdminLogin";
            panelCard.ResumeLayout(false);
            panelCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picUser).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelCard;
        private Button btnLogin;
        private TextBox txtAdminPass;
        private Label lblPassword;
        private TextBox txtEmail;
        private Label lblEmail;
        private Label lblSubtitle;
        private Label lblWelcomeAdmin;
        private PictureBox picUser;
        
    }
}