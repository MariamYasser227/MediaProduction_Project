namespace MediaProduction.Forms
{
    partial class MainDashboard
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }



        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnManageData = new Button();
            btnViewTables = new Button();
            btnViewInquiries = new Button();
            SuspendLayout();
            // 
            // btnManageData
            // 
            btnManageData.Location = new Point(23, 10);
            btnManageData.Name = "btnManageData";
            btnManageData.Size = new Size(118, 47);
            btnManageData.TabIndex = 0;
            btnManageData.Text = "Manage Data";
            btnManageData.UseVisualStyleBackColor = true;
            // 
            // btnViewTables
            // 
            btnViewTables.Location = new Point(184, 12);
            btnViewTables.Name = "btnViewTables";
            btnViewTables.Size = new Size(109, 45);
            btnViewTables.TabIndex = 1;
            btnViewTables.Text = "View Data";
            btnViewTables.UseVisualStyleBackColor = true;
            // 
            // btnViewInquiries
            // 
            btnViewInquiries.Font = new Font("Segoe UI", 9F);
            btnViewInquiries.Location = new Point(339, 12);
            btnViewInquiries.Name = "btnViewInquiries";
            btnViewInquiries.Size = new Size(124, 45);
            btnViewInquiries.TabIndex = 2;
            btnViewInquiries.Text = "View Inquiries";
            btnViewInquiries.UseVisualStyleBackColor = true;
            // 
            // MainDashboard
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1112, 696);
            Controls.Add(btnViewInquiries);
            Controls.Add(btnViewTables);
            Controls.Add(btnManageData);
            Name = "MainDashboard";
            Text = "Form1";
            ResumeLayout(false);
        }

        #endregion

        private Button btnManageData;
        private Button btnViewTables;
        private Button btnViewInquiries;
    }
}