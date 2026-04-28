
using MySql.Data.MySqlClient;

namespace LoginSystem
{
    partial class RegisterForm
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
            txtFirstname = new TextBox();
            lblFirstname = new Label();
            txtLastname = new TextBox();
            lblLastname = new Label();
            txtPassword = new TextBox();
            lblPassword = new Label();
            txtEmail = new TextBox();
            lblEmail = new Label();
            btnRegister = new Button();
            lblCreateAccount = new Label();
            SuspendLayout();
            // 
            // txtFirstname
            // 
            txtFirstname.Location = new Point(42, 164);
            txtFirstname.Name = "txtFirstname";
            txtFirstname.PlaceholderText = "Enter your Firstname";
            txtFirstname.Size = new Size(261, 27);
            txtFirstname.TabIndex = 17;
            // 
            // lblFirstname
            // 
            lblFirstname.AutoSize = true;
            lblFirstname.BackColor = Color.Transparent;
            lblFirstname.Location = new Point(27, 128);
            lblFirstname.Name = "lblFirstname";
            lblFirstname.Size = new Size(73, 20);
            lblFirstname.TabIndex = 16;
            lblFirstname.Text = "Firstname";
            // 
            // txtLastname
            // 
            txtLastname.Location = new Point(42, 244);
            txtLastname.Name = "txtLastname";
            txtLastname.PlaceholderText = "Enter your Lastname";
            txtLastname.Size = new Size(261, 27);
            txtLastname.TabIndex = 20;
            // 
            // lblLastname
            // 
            lblLastname.AutoSize = true;
            lblLastname.BackColor = Color.Transparent;
            lblLastname.Location = new Point(25, 210);
            lblLastname.Name = "lblLastname";
            lblLastname.Size = new Size(72, 20);
            lblLastname.TabIndex = 19;
            lblLastname.Text = "Lastname";
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(42, 412);
            txtPassword.Name = "txtPassword";
            txtPassword.PlaceholderText = "Enter your Password";
            txtPassword.Size = new Size(261, 27);
            txtPassword.TabIndex = 24;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.BackColor = Color.Transparent;
            lblPassword.Location = new Point(27, 380);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(70, 20);
            lblPassword.TabIndex = 23;
            lblPassword.Text = "Password";
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(42, 332);
            txtEmail.Name = "txtEmail";
            txtEmail.PlaceholderText = "Enter your Email";
            txtEmail.Size = new Size(261, 27);
            txtEmail.TabIndex = 22;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.BackColor = Color.Transparent;
            lblEmail.Location = new Point(27, 293);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(46, 20);
            lblEmail.TabIndex = 21;
            lblEmail.Text = "Email";
            // 
            // btnRegister
            // 
            btnRegister.BackColor = Color.MediumBlue;
            btnRegister.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRegister.Image = Properties.Resources.picture;
            btnRegister.Location = new Point(93, 463);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(177, 68);
            btnRegister.TabIndex = 25;
            btnRegister.Text = "Sign Up";
            btnRegister.UseVisualStyleBackColor = false;
            btnRegister.Click += btnRegister_Click;
            // 
            // lblCreateAccount
            // 
            lblCreateAccount.BackColor = Color.Transparent;
            lblCreateAccount.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCreateAccount.Location = new Point(93, 47);
            lblCreateAccount.Name = "lblCreateAccount";
            lblCreateAccount.Size = new Size(178, 40);
            lblCreateAccount.TabIndex = 18;
            lblCreateAccount.Text = "Create Account";
            // 
            // RegisterForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            BackgroundImage = Properties.Resources.e5ef0ab7d2b45522a97825c4b47cb63a1;
            ClientSize = new Size(382, 653);
            Controls.Add(btnRegister);
            Controls.Add(txtPassword);
            Controls.Add(lblPassword);
            Controls.Add(txtEmail);
            Controls.Add(lblEmail);
            Controls.Add(txtLastname);
            Controls.Add(lblLastname);
            Controls.Add(lblCreateAccount);
            Controls.Add(txtFirstname);
            Controls.Add(lblFirstname);
            Name = "RegisterForm";
            Text = "Register Form";
            ResumeLayout(false);
            PerformLayout();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            try
            {
                string connStr = "server=localhost;user=root;password=;database=hotel_system;";

                using (MySqlConnection conn = new MySqlConnection(connStr))
                {
                    conn.Open();

                    string query = "INSERT INTO users (firstname, lastname, email, password) VALUES (@fname, @lname, @email, @pass)";

                    MySqlCommand cmd = new MySqlCommand(query, conn);

                    cmd.Parameters.AddWithValue("@fname", txtFirstname.Text);
                    cmd.Parameters.AddWithValue("@lname", txtLastname.Text);
                    cmd.Parameters.AddWithValue("@email", txtEmail.Text);
                    cmd.Parameters.AddWithValue("@pass", txtPassword.Text);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Account Created Successfully!");

                    // 👉 Open Guest Form
                    GuestForm guest = new GuestForm();
                    guest.Show();

                    // 👉 Hide or close current Register Form
                    this.Hide(); // pwede din this.Close();

                    // Clear fields
                    txtFirstname.Clear();
                    txtLastname.Clear();
                    txtEmail.Clear();
                    txtPassword.Clear();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        #endregion

        private TextBox txtFirstname;
        private Label lblFirstname;
        private TextBox txtLastname;
        private Label lblLastname;
        private TextBox txtPassword;
        private Label lblPassword;
        private TextBox txtEmail;
        private Label lblEmail;
        private Button btnRegister;
        private Label lblCreateAccount;
    }
}