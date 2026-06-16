using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace sportClubManagmentSystem
{
    public partial class frmsports : Form
    {
        public frmsports()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void btnspupdate_Click(object sender, EventArgs e)
        {
            string connection = @"Data Source=DESKTOP-DH91VFH;Initial Catalog=Sport;Integrated Security=True";
            string query = "UPDATE sport SET Sport_ID = '" + txtspsportid.Text + "', Name = '" + txtspsportname.Text + "', Fee = '" + txtspfee.Text + "', Timming = '" + txtsptimming.Text + "' WHERE Sport_ID = '" + txtspsportid.Text + "'";


            SqlConnection conn = new SqlConnection(connection);
            SqlCommand cmd = new SqlCommand(query, conn);

            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();

            refreshdata();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            frmanalysis m = new frmanalysis();
            this.Hide();
            m.Show();
        }

        private void btnspsave_Click(object sender, EventArgs e)
        {
            string connection = @"Data Source=DESKTOP-DH91VFH;Initial Catalog=Sport;Integrated Security=True";
            string query = "Insert into sport Values ('" + this.txtspsportid.Text + "' , '" + this.txtspsportname.Text + "' , '" + this.txtspfee.Text + "' , '" + this.txtsptimming.Text + "')";

            SqlConnection conn = new SqlConnection(connection);
            SqlCommand cmd = new SqlCommand(query, conn);

            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();

            MessageBox.Show("SuccessFully Added!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

            refreshdata();

        }

        private void btnsppalyers_Click(object sender, EventArgs e)
        {
            frmplayers m = new frmplayers();
            this.Hide();
            m.Show();
        }

        private void btnsplogout_Click(object sender, EventArgs e)
        {
            Frmlogin m = new Frmlogin();
            this.Hide();
            m.Show();
        }

        private void btnspstaff_Click(object sender, EventArgs e)
        {
            frmstaff m = new frmstaff();
            this.Hide();
            m.Show();
        }

        private void dgvsport_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {


        }

        private void btnspdelete_Click(object sender, EventArgs e)
        {
            string connection = @"Data Source=DESKTOP-DH91VFH;Initial Catalog=Sport;Integrated Security=True";
            string query = "DELETE FROM sport WHERE Sport_ID = '" + txtspsportid.Text + "'";


            SqlConnection conn = new SqlConnection(connection);
            SqlCommand cmd = new SqlCommand(query, conn);

            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();

            refreshdata();

        }
        private void refreshdata()
        {
            string connection = @"Data Source=DESKTOP-DH91VFH;Initial Catalog=Sport;Integrated Security=True";
            string query = "Select *from sport";

            SqlConnection conn = new SqlConnection(connection);
            SqlDataAdapter dataAdapter = new SqlDataAdapter(query, conn);
            SqlCommand cmd = new SqlCommand();

            cmd.Connection = conn;
            cmd.CommandText = query;
            DataSet dataset = new DataSet();
            conn.Open();
            dataAdapter.Fill(dataset);
            conn.Close();

            dgvsport.DataSource = dataset.Tables[0];

            dgvsport.CellClick += (sender, e) =>
            {
                if (e.RowIndex >= 0) 
                {
                    DataGridViewRow selectedRow = dgvsport.Rows[e.RowIndex];

                    string id = selectedRow.Cells["Sport_ID"].Value.ToString();
                    string name = selectedRow.Cells["Name"].Value.ToString();
                    string fe = selectedRow.Cells["Fee"].Value.ToString();
                    string tmng = selectedRow.Cells["Timming"].Value.ToString();

                    txtspsportid.Text = id;
                    txtspsportname.Text = name;
                    txtspfee.Text = fe;
                    txtsptimming.Text = tmng;

                }
            };

        }

        private void frmsports_Load(object sender, EventArgs e)
        {
            refreshdata();
        }

        int key = 0;

        private void dgvsport_CellClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}