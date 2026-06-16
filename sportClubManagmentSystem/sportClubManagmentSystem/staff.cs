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
    public partial class frmstaff : Form
    {
        public frmstaff()
        {
            InitializeComponent();
            refresh();
        }
        private void refresh() {
            string connection = @"Data Source=DESKTOP-DH91VFH;Initial Catalog=Sport;Integrated Security=True";
            string query = "SELECT * FROM staff_2";
            using (SqlConnection conn = new SqlConnection(connection))
            {
                conn.Open();
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                DataTable dataTable = new DataTable();
                adapter.Fill(dataTable);
                dgvstaff.DataSource = dataTable;

                dgvstaff.CellClick += (sender, e) =>
                {
                    if (e.RowIndex >= 0)
                    {
                        DataGridViewRow selectedRow = dgvstaff.Rows[e.RowIndex];

                        string staffId = selectedRow.Cells["Staff_ID"].Value.ToString();
                        string name = selectedRow.Cells["Name"].Value.ToString();
                        string gender = selectedRow.Cells["Gender"].Value.ToString();
                        string joiningDate = selectedRow.Cells["Joining_Date"].Value.ToString();
                        string dob = selectedRow.Cells["Date_of_Birth"].Value.ToString();
                        string contact = selectedRow.Cells["Contact"].Value.ToString();
                        string address = selectedRow.Cells["Address"].Value.ToString();
                        string coachinSport = selectedRow.Cells["Coaching_Sport"].Value.ToString();

                        txtststaffid.Text = staffId;
                        txtstname.Text = name;
                        cmbstgender.Text = gender;
                        txtstjoiningdate.Text = joiningDate;
                        dateTimePicker1.Text = dob;
                        txtstcontact.Text = contact;
                        txtaddress.Text = address;
                        txtstcoachingsport.Text = coachinSport;

                        
                    }
                };



            }
        }

        private void frmstaff_Load(object sender, EventArgs e)
        {

        }

        private void label18_Click(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void label16_Click(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnstsave_Click(object sender, EventArgs e)
        {
            string connection = @"Data Source=DESKTOP-DH91VFH;Initial Catalog=Sport;Integrated Security=True";
            string query = "Insert into staff_2 Values ('" + this.txtststaffid.Text + "' , '" + this.txtstname.Text + "' , '" + this.cmbstgender.Text + "' , '" + this.txtstjoiningdate.Text + "' , '" + this.dateTimePicker1.Text + "' , '" + this.txtstcontact.Text + "' , '" + this.txtaddress.Text + "' , '" + this.txtstcoachingsport.Text + "')";

            SqlConnection conn = new SqlConnection(connection);
            SqlCommand cmd = new SqlCommand(query, conn);

            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();

            refresh();

            MessageBox.Show("SuccessFully Added!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }

        private void txtstname_TextChanged(object sender, EventArgs e)
        {

        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void dgvstaff_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnstpalyers_Click(object sender, EventArgs e)
        {
            frmplayers m = new frmplayers();
            this.Hide();
            m.Show();

        }

        private void btnstlogout_Click(object sender, EventArgs e)
        {
            Frmlogin m = new Frmlogin();
            this.Hide();
            m.Show();
        }

        private void btnstsports_Click(object sender, EventArgs e)
        {
            frmsports m = new frmsports();
            this.Hide();
            m.Show();
        }

        private void btnstanalysis_Click(object sender, EventArgs e)
        {
            frmanalysis m = new frmanalysis();
            this.Hide();
            m.Show();
        }

        private void btnstdelete_Click(object sender, EventArgs e)
        {
            string connection = @"Data Source=DESKTOP-DH91VFH;Initial Catalog=Sport;Integrated Security=True";
            string query = "DELETE FROM staff_2 WHERE Staff_ID = '" + txtststaffid.Text + "'";


            SqlConnection conn = new SqlConnection(connection);
            SqlCommand cmd = new SqlCommand(query, conn);

            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();

            refresh();
        }

        private void btnstupdate_Click(object sender, EventArgs e)
        {
            string connection = @"Data Source=DESKTOP-DH91VFH;Initial Catalog=Sport;Integrated Security=True";
            string query = "UPDATE staff_2 SET Name = '" + txtstname.Text + "', Gender = '" + cmbstgender.Text + "', Joining_Date = '" + txtstjoiningdate.Text + "', Date_of_Birth = '" + dateTimePicker1.Text + "',  Contact = '" + txtstcontact.Text + "', Address = '" + txtaddress.Text + "', Coaching_Sport = '" + txtstcoachingsport.Text + "' WHERE Staff_ID = '" + txtststaffid.Text + "'";


            SqlConnection conn = new SqlConnection(connection);
            SqlCommand cmd = new SqlCommand(query, conn);

            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();

            refresh();
        }
    }
}
