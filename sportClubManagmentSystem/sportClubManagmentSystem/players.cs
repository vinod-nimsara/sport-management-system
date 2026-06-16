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
    public partial class frmplayers : Form
    {
        public frmplayers()
        {
            InitializeComponent();
            refresh();
        }

        private void refresh() {
            string connection = @"Data Source=DESKTOP-DH91VFH;Initial Catalog=Sport;Integrated Security=True";
            string query = "SELECT * FROM players_table_2";
            using (SqlConnection conn = new SqlConnection(connection))
            {
                conn.Open();
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                DataTable dataTable = new DataTable();
                adapter.Fill(dataTable);
                dgvplayerlist.DataSource = dataTable;

                dgvplayerlist.CellClick += (sender, e) =>
                {
                    if (e.RowIndex >= 0)
                    {
                        DataGridViewRow selectedRow = dgvplayerlist.Rows[e.RowIndex];

                        string playerId = selectedRow.Cells["Player_ID"].Value.ToString();
                        string name = selectedRow.Cells["Name"].Value.ToString();
                        string sportName = selectedRow.Cells["Sport_Name"].Value.ToString();
                        string gender = selectedRow.Cells["Gender"].Value.ToString();
                        string address = selectedRow.Cells["Address"].Value.ToString();
                        string contact = selectedRow.Cells["Contact"].Value.ToString();
                        string fee = selectedRow.Cells["Fee"].Value.ToString();
                        string dob = selectedRow.Cells["Date_of_Birth"].Value.ToString();
                        string incomDate = selectedRow.Cells["Incomming_Date"].Value.ToString();

                        txtplplayerid.Text = playerId;
                        txtplname.Text = name;
                        txtplsportname.Text = sportName;
                        cmbplgender.Text = gender;
                        txtpladdress.Text = address;
                        txtplcontact.Text = contact;
                        txtplfee.Text = fee;
                        dateTimePicker2.Text = dob;
                        dateTimePicker3.Text = incomDate;
                    }
                };



            }
        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void btnplsports_Click(object sender, EventArgs e)
        {
            frmsports m = new frmsports();
            this.Hide();
            m.Show();
        }

        private void btnplupdate_Click(object sender, EventArgs e)
        {
            string connection = @"Data Source=DESKTOP-DH91VFH;Initial Catalog=Sport;Integrated Security=True";
            string query = "UPDATE players_table_2 SET Player_ID = '" + txtplplayerid.Text + "', Name = '" + txtplname.Text + "', Sport_Name = '" + txtplfee.Text + "', Date_Of_Birth = '" + dateTimePicker2.Text + "',  Incomming_Date = '" + dateTimePicker3.Text + "' WHERE Player_ID = '" + txtplplayerid.Text + "'";


            SqlConnection conn = new SqlConnection(connection);
            SqlCommand cmd = new SqlCommand(query, conn);

            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();

            refresh();
        }

        private void btnplsave_Click(object sender, EventArgs e)
        {
            string connection = @"Data Source=DESKTOP-DH91VFH;Initial Catalog=Sport;Integrated Security=True";
            string query = "Insert into players_table_2 Values ('" + this.txtplplayerid.Text + "' , '" + this.txtplname.Text + "' , '" + this.txtplsportname.Text + "' , '" + this.cmbplgender.Text + "' , '" + this.txtpladdress.Text + "' , '" + this.txtplcontact.Text + "' , '" + this.txtplfee.Text + "' , '" + this.dateTimePicker2.Text + "' , '" + this.dateTimePicker3.Text + "')";

            SqlConnection conn = new SqlConnection(connection);
            SqlCommand cmd = new SqlCommand(query, conn);

            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();

            refresh();

            MessageBox.Show("SuccessFully Added!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

            

        }

        private void frmplayers_Load(object sender, EventArgs e)
        {

        }

        private void btnpldelete_Click(object sender, EventArgs e)
        {
            string connection = @"Data Source=DESKTOP-DH91VFH;Initial Catalog=Sport;Integrated Security=True";
            string query = "DELETE FROM players_table_2 WHERE Player_ID = '" + txtplplayerid.Text + "'";


            SqlConnection conn = new SqlConnection(connection);
            SqlCommand cmd = new SqlCommand(query, conn);

            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();

            refresh();
        }

        private void btnpllogout_Click(object sender, EventArgs e)
        {
            Frmlogin m = new Frmlogin();
            this.Hide();
            m.Show();
        }

        private void btnplpalyers_Click(object sender, EventArgs e)
        {

        }

        private void btnanstaff_Click(object sender, EventArgs e)
        {
            frmstaff m = new frmstaff();
            this.Hide();
            m.Show();
        }

        private void btnananalysis_Click(object sender, EventArgs e)
        {
            frmanalysis m = new frmanalysis();
            this.Hide();
            m.Show();

        }

        private void dgvplayerlist_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
