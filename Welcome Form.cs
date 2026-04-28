using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LoginSystem
{
    public partial class WelcomeForm : Form
    {
        public WelcomeForm()
        {
            InitializeComponent();
        }

        private void lblWelcometoOurPlatform_Click(object sender, EventArgs e)
        {

        }

        private void btnStarted_Click(object sender, EventArgs e)
        {
            GuestForm choose = new GuestForm();
            choose.Show();
            this.Hide();
        }

        private void picImage_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void panelMine_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
