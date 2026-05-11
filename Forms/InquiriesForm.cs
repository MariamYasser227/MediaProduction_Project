using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace MediaProduction.Forms
{
    public partial class InquiriesForm : Form
    {
        string connString = Models.DataConnection.ConnectionString;

        public InquiriesForm()
        {
            InitializeComponent();
        }

        private void LoadInquiry(string query)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connString))
                {
                    SqlDataAdapter adapter = new SqlDataAdapter(query, con);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgvInquiries.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        // 1. Most Demanded Skill
        private void btnInquiry1_Click(object sender, EventArgs e)
        {
            string sql = @"SELECT TOP 1 PS.Skills, COUNT(SB.Session_No) AS TotalSessions
                           FROM PROFESSIONAL_SKILLS PS
                           JOIN STAFFED_BY SB ON PS.Professional_ID = SB.Professional_ID
                           GROUP BY PS.Skills
                           ORDER BY TotalSessions DESC;";
            LoadInquiry(sql);
        }

        // 2. Projects with no sessions last month
        private void btnInquiry2_Click(object sender, EventArgs e)
        {
            string sql = @"SELECT Title FROM PROJECT WHERE Proj_ID NOT IN (
                           SELECT Proj_ID FROM SESSION WHERE MONTH(Date) = MONTH(GETDATE()) - 1 
                           AND YEAR(Date) = YEAR(GETDATE()));";
            LoadInquiry(sql);
        }

        // 3. Professional with most equipment used
        private void btnInquiry3_Click(object sender, EventArgs e)
        {
            string sql = @"SELECT TOP 1 P.Name, COUNT(DISTINCT A.Serial_Number) AS EquipmentCount
                           FROM PROFESSIONAL P
                           JOIN ASSIGNMENT A ON P.Professional_ID = A.Responsible_Professional_ID
                           JOIN SESSION S ON A.Session_No = S.Session_No AND A.Proj_ID = S.Proj_ID
                           WHERE MONTH(S.Date) = MONTH(GETDATE()) - 1
                           GROUP BY P.Professional_ID, P.Name
                           ORDER BY EquipmentCount DESC;";
            LoadInquiry(sql);
        }

        // 4. Studios not used last month
        private void btnInquiry4_Click(object sender, EventArgs e)
        {
            string sql = @"SELECT Studio_ID, Type, Wing FROM STUDIO WHERE Studio_ID NOT IN (
                           SELECT Studio_ID FROM SESSION WHERE MONTH(Date) = MONTH(GETDATE()) - 1);";
            LoadInquiry(sql);
        }

        // 5. Equipment used per project last month
        private void btnInquiry5_Click(object sender, EventArgs e)
        {
            string sql = @"SELECT PR.Title, E.Type AS EquipmentType, E.Serial_Number
                           FROM PROJECT PR
                           JOIN SESSION S ON PR.Proj_ID = S.Proj_ID
                           JOIN ASSIGNMENT A ON S.Session_No = A.Session_No AND S.Proj_ID = A.Proj_ID
                           JOIN EQUIPMENT E ON A.Serial_Number = E.Serial_Number
                           WHERE MONTH(S.Date) = MONTH(GETDATE()) - 1;";
            LoadInquiry(sql);
        }

        // 6. Professional workload last month
        private void btnInquiry6_Click(object sender, EventArgs e)
        {
            string sql = @"SELECT P.Professional_ID, P.Name, COUNT(DISTINCT SB.Proj_ID) AS ProjectsLastMonth
                           FROM PROFESSIONAL P
                           LEFT JOIN STAFFED_BY SB ON P.Professional_ID = SB.Professional_ID
                           LEFT JOIN SESSION S ON SB.Session_No = S.Session_No AND SB.Proj_ID = S.Proj_ID
                           WHERE MONTH(S.Date) = MONTH(GETDATE()) - 1 OR S.Date IS NULL
                           GROUP BY P.Professional_ID, P.Name;";
            LoadInquiry(sql);
        }
    }
}