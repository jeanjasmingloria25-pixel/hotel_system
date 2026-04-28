using Org.BouncyCastle.Pqc.Crypto.Lms;

namespace LoginSystem
{
    public partial class GuestForm : Form
    {
        public GuestForm()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void panelMain_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panelUser_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lblAdminDesc_Click(object sender, EventArgs e)
        {

        }

        private void lbladminTitle_Click(object sender, EventArgs e)
        {

        }

        private void picUser_Click(object sender, EventArgs e)
        {

        }

        private void lblAdminArrow_Click(object sender, EventArgs e)
        {

        }

        private void panelAdmin_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnGuest_Click(object sender, EventArgs e)
        {
            UserLogin user = new UserLogin();
            user.Show();
            this.Hide();
        }

        private void btnAdmin_Click(object sender, EventArgs e)
        {
            string code = Microsoft.VisualBasic.Interaction.InputBox(
                "Enter Admin Access Code:",
                "Admin Only",
                "");

            if (code == "admin123") // palitan mo
            {
                AdminLogin admin = new AdminLogin();
                admin.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Access Denied!");
            }
        }
    }
}
