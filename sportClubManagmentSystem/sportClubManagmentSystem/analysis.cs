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
    public partial class frmanalysis : Form
    {
        public frmanalysis()
        {
            InitializeComponent();
            refresh();
        }
        private void refresh()
        {
            string connection = @"Data Source=DESKTOP-DH91VFH;Initial Catalog=Sport;Integrated Security=True";
            string query = "SELECT * FROM analysis_3";
            using (SqlConnection conn = new SqlConnection(connection))
            {
                conn.Open();
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                DataTable dataTable = new DataTable();
                adapter.Fill(dataTable);
                dgvnalysis.DataSource = dataTable;

                dgvnalysis.CellClick += (sender, e) =>
                {
                    if (e.RowIndex >= 0)
                    {
                        DataGridViewRow selectedRow = dgvnalysis.Rows[e.RowIndex];

                        string playerId = selectedRow.Cells["Player_ID"].Value.ToString();
                        string playerName = selectedRow.Cells["Player_Name"].Value.ToString();
                        string sponserName = selectedRow.Cells["Sponser_Name"].Value.ToString();
                        string moneyRecieved = selectedRow.Cells["Money_Recieved"].Value.ToString();
                        string date = selectedRow.Cells["Date"].Value.ToString();

                        txtanplayerid.Text = playerId;
                        txtanplayername.Text = playerName;
                        txtansponsername.Text = sponserName;
                        txtanmoneyrecieved.Text = moneyRecieved;
                        dateTimePicker1.Text = date;
                        

                    }
                };



            }
        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void frmanalysis_Load(object sender, EventArgs e)
        {

        }

        private void btnanlogout_Click(object sender, EventArgs e)
        {
            Frmlogin m = new Frmlogin();
            this.Hide();
            m.Show();
        }

        private void btnansports_Click(object sender, EventArgs e)
        {
            frmsports m = new frmsports();
            this.Hide();
            m.Show();
        }

        private void btnanplayers_Click(object sender, EventArgs e)
        {
            frmplayers m = new frmplayers();
            this.Hide();
            m.Show();
        }

        private void btnansrtaff_Click(object sender, EventArgs e)
        {
            frmstaff m = new frmstaff();
            this.Hide();
            m.Show();
        }

        private void btnansave_Click(object sender, EventArgs e)
        {
            string connection = @"Data Source=DESKTOP-DH91VFH;Initial Catalog=Sport;Integrated Security=True";
            string query = "Insert into analysis_3 Values ('" + this.txtanplayerid.Text + "' , '" + this.txtanplayername.Text + "' , '" + this.txtansponsername.Text + "' , '" + this.txtanmoneyrecieved.Text + "' , '" + this.dateTimePicker1.Text + "')";

            SqlConnection conn = new SqlConnection(connection);
            SqlCommand cmd = new SqlCommand(query, conn);

            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();

            refresh();

            MessageBox.Show("SuccessFully Added!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }

        private void btnandelete_Click(object sender, EventArgs e)
        {
            string connection = @"Data Source=DESKTOP-DH91VFH;Initial Catalog=Sport;Integrated Security=True";
            string query = "DELETE FROM analysis_3 WHERE Player_ID = '" + txtanplayerid.Text + "'";


            SqlConnection conn = new SqlConnection(connection);
            SqlCommand cmd = new SqlCommand(query, conn);

            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();

            refresh();
        }

        private void txtanplayerid_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnanupdate_Click(object sender, EventArgs e)
        {
            string connection = @"Data Source=DESKTOP-DH91VFH;Initial Catalog=Sport;Integrated Security=True";
            string query = "UPDATE analysis_3 SET Player_ID = '" + txtanplayerid.Text + "', Player_Name = '" + txtanplayername.Text + "', Sponser_Name = '" + txtansponsername.Text + "', Money_Recieved = '" + txtanmoneyrecieved.Text + "',  Date = '" + dateTimePicker1.Text + "' WHERE Player_ID = '" + txtanplayerid.Text + "'";


            SqlConnection conn = new SqlConnection(connection);
            SqlCommand cmd = new SqlCommand(query, conn);

            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();

            refresh();
        }
    }
}
