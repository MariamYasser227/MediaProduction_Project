using System;
using System.Windows.Forms;

namespace MediaProduction.Forms
{
    public partial class MainDashboard : Form
    {
        public MainDashboard()
        {
            InitializeComponent();

            this.btnManageData.Click += new EventHandler(this.btnManageData_Click);

            this.btnViewTables.Click += new EventHandler(this.btnViewTables_Click);

            this.btnViewInquiries.Click += new EventHandler(this.btnViewInquiries_Click);

        }

        private void btnManageData_Click(object sender, EventArgs e)
        {
            ManageDataForm manageForm = new ManageDataForm();
            manageForm.Show();
        }

        private void btnViewTables_Click(object sender, EventArgs e)
        {
            ViewTablesForm tablesForm = new ViewTablesForm();
            tablesForm.Show();
        }
        private void btnViewInquiries_Click(object sender, EventArgs e)
        {
            InquiriesForm inquiryForm = new InquiriesForm();
            inquiryForm.Show();
        }


        
    }
}