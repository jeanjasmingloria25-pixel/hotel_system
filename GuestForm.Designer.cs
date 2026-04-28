
namespace LoginSystem
{
    partial class GuestForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panelMain = new Panel();
            panelAdmin = new Panel();
            btnAdmin = new Button();
            picAdmin = new PictureBox();
            lblAdminDesc = new Label();
            lbladminTitle = new Label();
            panelUser = new Panel();
            btnGuestStarted = new Button();
            picUser = new PictureBox();
            lblUserDesc = new Label();
            lblGuests = new Label();
            label1 = new Label();
            lblChooseyouraccounttype = new Label();
            lblSubtitle = new Label();
            panelMain.SuspendLayout();
            panelAdmin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picAdmin).BeginInit();
            panelUser.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picUser).BeginInit();
            SuspendLayout();
            // 
            // panelMain
            // 
            panelMain.BackColor = Color.LavenderBlush;
            panelMain.BackgroundImage = Properties.Resources._2674c74f30703a03243419e0fb717fb6;
            panelMain.BorderStyle = BorderStyle.FixedSingle;
            panelMain.Controls.Add(panelAdmin);
            panelMain.Controls.Add(panelUser);
            panelMain.Location = new Point(21, 90);
            panelMain.Name = "panelMain";
            panelMain.Size = new Size(350, 501);
            panelMain.TabIndex = 0;
            panelMain.Paint += panelMain_Paint;
            // 
            // panelAdmin
            // 
            panelAdmin.BackColor = Color.Lavender;
            panelAdmin.BackgroundImage = Properties.Resources.background;
            panelAdmin.BorderStyle = BorderStyle.FixedSingle;
            panelAdmin.Controls.Add(btnAdmin);
            panelAdmin.Controls.Add(picAdmin);
            panelAdmin.Controls.Add(lblAdminDesc);
            panelAdmin.Controls.Add(lbladminTitle);
            panelAdmin.Location = new Point(22, 252);
            panelAdmin.Name = "panelAdmin";
            panelAdmin.Size = new Size(297, 178);
            panelAdmin.TabIndex = 1;
            panelAdmin.Paint += panelAdmin_Paint_1;
            // 
            // btnAdmin
            // 
            btnAdmin.BackColor = Color.Transparent;
            btnAdmin.Image = Properties.Resources.picture4;
            btnAdmin.Location = new Point(99, 108);
            btnAdmin.Name = "btnAdmin";
            btnAdmin.Size = new Size(75, 33);
            btnAdmin.TabIndex = 6;
            btnAdmin.Text = "→";
            btnAdmin.UseVisualStyleBackColor = false;
            btnAdmin.Click += btnAdmin_Click;
            // 
            // picAdmin
            // 
            picAdmin.BackColor = Color.Transparent;
            picAdmin.Image = Properties.Resources.admin1;
            picAdmin.Location = new Point(15, 52);
            picAdmin.Name = "picAdmin";
            picAdmin.Size = new Size(50, 50);
            picAdmin.SizeMode = PictureBoxSizeMode.Zoom;
            picAdmin.TabIndex = 2;
            picAdmin.TabStop = false;
            // 
            // lblAdminDesc
            // 
            lblAdminDesc.BackColor = Color.Transparent;
            lblAdminDesc.Location = new Point(99, 56);
            lblAdminDesc.Name = "lblAdminDesc";
            lblAdminDesc.Size = new Size(200, 40);
            lblAdminDesc.TabIndex = 1;
            lblAdminDesc.Text = "Login as an admin to  manage the System";
            lblAdminDesc.Click += lblAdminDesc_Click;
            // 
            // lbladminTitle
            // 
            lbladminTitle.AutoSize = true;
            lbladminTitle.BackColor = Color.Transparent;
            lbladminTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbladminTitle.Location = new Point(109, 25);
            lbladminTitle.Name = "lbladminTitle";
            lbladminTitle.Size = new Size(74, 28);
            lbladminTitle.TabIndex = 0;
            lbladminTitle.Text = "Admin";
            lbladminTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // panelUser
            // 
            panelUser.BackColor = Color.Lavender;
            panelUser.BackgroundImage = Properties.Resources.background;
            panelUser.BorderStyle = BorderStyle.FixedSingle;
            panelUser.Controls.Add(btnGuestStarted);
            panelUser.Controls.Add(picUser);
            panelUser.Controls.Add(lblUserDesc);
            panelUser.Controls.Add(lblGuests);
            panelUser.Location = new Point(22, 17);
            panelUser.Name = "panelUser";
            panelUser.Size = new Size(297, 178);
            panelUser.TabIndex = 0;
            panelUser.Paint += panelUser_Paint;
            // 
            // btnGuestStarted
            // 
            btnGuestStarted.BackColor = Color.Transparent;
            btnGuestStarted.Image = Properties.Resources.picture3;
            btnGuestStarted.Location = new Point(99, 99);
            btnGuestStarted.Name = "btnGuestStarted";
            btnGuestStarted.Size = new Size(75, 33);
            btnGuestStarted.TabIndex = 5;
            btnGuestStarted.Text = "→";
            btnGuestStarted.UseVisualStyleBackColor = false;
            btnGuestStarted.Click += btnGuest_Click;
            // 
            // picUser
            // 
            picUser.BackColor = Color.Transparent;
            picUser.Image = Properties.Resources.contact;
            picUser.Location = new Point(15, 52);
            picUser.Name = "picUser";
            picUser.Size = new Size(67, 59);
            picUser.SizeMode = PictureBoxSizeMode.Zoom;
            picUser.TabIndex = 3;
            picUser.TabStop = false;
            picUser.Click += picUser_Click;
            // 
            // lblUserDesc
            // 
            lblUserDesc.BackColor = Color.Transparent;
            lblUserDesc.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblUserDesc.Location = new Point(99, 56);
            lblUserDesc.Name = "lblUserDesc";
            lblUserDesc.Size = new Size(185, 40);
            lblUserDesc.TabIndex = 2;
            lblUserDesc.Text = "Login as a guest to access Account";
            // 
            // lblGuests
            // 
            lblGuests.AutoSize = true;
            lblGuests.BackColor = Color.Transparent;
            lblGuests.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblGuests.Location = new Point(109, 25);
            lblGuests.Name = "lblGuests";
            lblGuests.Size = new Size(75, 31);
            lblGuests.TabIndex = 0;
            lblGuests.Text = "Guest";
            // 
            // label1
            // 
            label1.Location = new Point(0, 0);
            label1.Name = "label1";
            label1.Size = new Size(100, 23);
            label1.TabIndex = 0;
            // 
            // lblChooseyouraccounttype
            // 
            lblChooseyouraccounttype.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblChooseyouraccounttype.ForeColor = Color.FromArgb(51, 51, 51);
            lblChooseyouraccounttype.Location = new Point(3, 22);
            lblChooseyouraccounttype.Name = "lblChooseyouraccounttype";
            lblChooseyouraccounttype.Size = new Size(382, 40);
            lblChooseyouraccounttype.TabIndex = 1;
            lblChooseyouraccounttype.Text = "Choose your account type";
            lblChooseyouraccounttype.TextAlign = ContentAlignment.MiddleCenter;
            lblChooseyouraccounttype.Click += label1_Click_1;
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.ForeColor = Color.DimGray;
            lblSubtitle.Location = new Point(70, 67);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(242, 20);
            lblSubtitle.TabIndex = 2;
            lblSubtitle.Text = "Please select an option to Continue";
            lblSubtitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // GuestForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(382, 653);
            Controls.Add(lblSubtitle);
            Controls.Add(lblChooseyouraccounttype);
            Controls.Add(panelMain);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Location = new Point(80, 15);
            MaximizeBox = false;
            Name = "GuestForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Login System";
            Load += Form1_Load;
            panelMain.ResumeLayout(false);
            panelAdmin.ResumeLayout(false);
            panelAdmin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picAdmin).EndInit();
            panelUser.ResumeLayout(false);
            panelUser.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picUser).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private void panelAdmin_Paint_1(object sender, PaintEventArgs e)
        {
            // leave empty

        }

        #endregion

        private Panel panelMain;
        private Label lblChooseyouraccounttype;
        private Panel panelUser;
        private Panel panelAdmin;
        private Label lblGuests;
        private Label lblUserDesc;
        private Label lbladminTitle;
        private Label lblAdminDesc;
        private PictureBox picUser;
        private Label label1;
        private PictureBox picAdmin;
        private Label lblAdminArrow;
        private Label lblSubtitle;
        private Button btnGuestStarted;
        private Button btnGuest;
        private Button btnAdmin;
        private object btnGuestStartedt;
    }
}
