using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace MediaProduction.Forms
{
    public partial class ViewTablesForm : Form
    {
        string connString = Models.DataConnection.ConnectionString;

        public ViewTablesForm()
        {
            InitializeComponent();
        }


        private void LoadData(string query)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connString))
                {
                    SqlDataAdapter adapter = new SqlDataAdapter(query, con);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    dataGridView1.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error occurred: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void btnProject_Click(object sender, EventArgs e)
        {
            LoadData("SELECT * FROM PROJECT");
        }

        private void btnProfessional_Click(object sender, EventArgs e)
        {
            LoadData("SELECT * FROM PROFESSIONAL");
        }

        private void btnEquipment_Click(object sender, EventArgs e)
        {
            LoadData("SELECT * FROM EQUIPMENT");
        }

        private void btnStudio_Click(object sender, EventArgs e)
        {
            LoadData("SELECT * FROM STUDIO");
        }

        private void btnSession_Click(object sender, EventArgs e)
        {
            LoadData("SELECT * FROM SESSION");
        }

        private void btnAssignment_Click(object sender, EventArgs e)
        {
            LoadData("SELECT * FROM ASSIGNMENT");
        }

        private void btnStaffedBy_Click(object sender, EventArgs e)
        {
            LoadData("SELECT * FROM STAFFED_BY");
        }

        private void btnProfSkill_Click(object sender, EventArgs e)
        {
            LoadData("SELECT * FROM PROFESSIONAL_SKILLS");
        }

       
    }
}