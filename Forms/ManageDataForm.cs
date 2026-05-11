using System;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace MediaProduction.Forms
{
    public partial class ManageDataForm : Form
    {
        string connString = Models.DataConnection.ConnectionString;

        public ManageDataForm()
        {
            InitializeComponent();
        }

        // ==========================================
        // HELPER METHOD (DRY Principle)
        // ==========================================
        private void ExecuteDatabaseQuery(string query, string successMessage)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connString))
                {
                    SqlCommand cmd = new SqlCommand(query, con);
                    con.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show(successMessage, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                // To prevent the app from crashing if there's a DB error or empty textbox
                MessageBox.Show("Error occurred: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ==========================================
        // 1. INSERT STATEMENTS
        // ==========================================
        private void btnInsertProject_Click(object sender, EventArgs e)
        {
            string query = "INSERT INTO PROJECT VALUES (" + txtProjID.Text + ", '" + txtProjTitle.Text + "', " + txtProjBudget.Text + ", '" + txtProjDeadline.Text + "')";
            ExecuteDatabaseQuery(query, "Project Inserted Successfully!");
        }

        private void btnInsertProfessional_Click(object sender, EventArgs e)
        {
            string query = "INSERT INTO PROFESSIONAL VALUES (" + txtProfID.Text + ", '" + txtProfName.Text + "', " + txtProfTotal.Text + ")";
            ExecuteDatabaseQuery(query, "Professional Inserted Successfully!");
        }

        private void btnInsertEquipment_Click(object sender, EventArgs e)
        {
            string query = "INSERT INTO EQUIPMENT VALUES (" + txtEquipSerial.Text + ", '" + txtEquipType.Text + "')";
            ExecuteDatabaseQuery(query, "Equipment Inserted Successfully!");
        }

        private void btnInsertStudio_Click(object sender, EventArgs e)
        {
            string query = "INSERT INTO STUDIO VALUES (" + txtStudioID.Text + ", '" + txtStudioType.Text + "', '" + txtStudioWing.Text + "')";
            ExecuteDatabaseQuery(query, "Studio Inserted Successfully!");
        }

        // ==========================================
        // 2. UPDATE STATEMENTS
        // ==========================================
        private void btnUpdateProject_Click(object sender, EventArgs e)
        {
            string query = "UPDATE PROJECT SET Budget = " + txtProjBudget.Text + " WHERE Proj_ID = " + txtProjID.Text;
            ExecuteDatabaseQuery(query, "Project Budget Updated Successfully!");
        }

        private void btnUpdateProfessional_Click(object sender, EventArgs e)
        {
            string query = "UPDATE PROFESSIONAL SET Name = '" + txtProfName.Text + "' WHERE Professional_ID = " + txtProfID.Text;
            ExecuteDatabaseQuery(query, "Professional Name Updated Successfully!");
        }

        private void btnUpdateEquipment_Click(object sender, EventArgs e)
        {
            string query = "UPDATE EQUIPMENT SET Type = '" + txtEquipType.Text + "' WHERE Serial_Number = " + txtEquipSerial.Text;
            ExecuteDatabaseQuery(query, "Equipment Type Updated Successfully!");
        }

        private void btnUpdateStudio_Click(object sender, EventArgs e)
        {
            string query = "UPDATE STUDIO SET Wing = '" + txtStudioWing.Text + "' WHERE Studio_ID = " + txtStudioID.Text;
            ExecuteDatabaseQuery(query, "Studio Wing Updated Successfully!");
        }

        // ==========================================
        // 3. DELETE STATEMENTS
        // ==========================================
        private void btnDeleteProject_Click(object sender, EventArgs e)
        {
            string query = "DELETE FROM PROJECT WHERE Proj_ID = " + txtProjID.Text;
            ExecuteDatabaseQuery(query, "Project Deleted Successfully!");
        }

        private void btnDeleteProfessional_Click(object sender, EventArgs e)
        {
            string query = "DELETE FROM PROFESSIONAL WHERE Professional_ID = " + txtProfID.Text;
            ExecuteDatabaseQuery(query, "Professional Deleted Successfully!");
        }

        private void btnDeleteEquipment_Click(object sender, EventArgs e)
        {
            string query = "DELETE FROM EQUIPMENT WHERE Serial_Number = " + txtEquipSerial.Text;
            ExecuteDatabaseQuery(query, "Equipment Deleted Successfully!");
        }

        private void btnDeleteStudio_Click(object sender, EventArgs e)
        {
            string query = "DELETE FROM STUDIO WHERE Studio_ID = " + txtStudioID.Text;
            ExecuteDatabaseQuery(query, "Studio Deleted Successfully!");
        }

        
    }
}