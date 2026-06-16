using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace sportClubManagmentSystem
{
    public partial class Frmlogin : Form
    {
        public Frmlogin()
        {
            InitializeComponent();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnloginlogin_Click(object sender, EventArgs e)
        {
            string user = "admin";
            string password = "2002";

            if (user == this.txtuser.Text && password == this.txtpassword.Text)
            {

                //object creation 
                frmsports m = new frmsports();

                this.Hide();
                m.Show();
            }
            else
            {
                MessageBox.Show("Login Invalid!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtuser.Clear();
                txtpassword.Clear();
            }
        }

        private void btnclearlogin_Click(object sender, EventArgs e)
        {
            //How to clear a textbox
            txtuser.Clear();
            txtpassword.Clear();
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {

        }

        private void btnloginexit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
