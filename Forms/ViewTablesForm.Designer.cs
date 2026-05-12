namespace MediaProduction.Forms
{
    partial class ViewTablesForm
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ViewTablesForm));
            dataGridView1 = new DataGridView();
            btnProject = new Button();
            btnProfessional = new Button();
            btnEquipment = new Button();
            btnStudio = new Button();
            btnSession = new Button();
            btnAssignment = new Button();
            btnStaffedBy = new Button();
            btnProfSkill = new Button();
            panel2 = new Panel();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = SystemColors.Control;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.Padding = new Padding(20);
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dataGridView1.DefaultCellStyle = dataGridViewCellStyle2;
            dataGridView1.Location = new Point(0, 226);
            dataGridView1.Margin = new Padding(20);
            dataGridView1.Name = "dataGridView1";
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.BackColor = SystemColors.Control;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            dataGridView1.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(1833, 838);
            dataGridView1.TabIndex = 0;
            // 
            // btnProject
            // 
            btnProject.Font = new Font("Segoe UI", 11F);
            btnProject.Location = new Point(424, 16);
            btnProject.Name = "btnProject";
            btnProject.Size = new Size(159, 58);
            btnProject.TabIndex = 1;
            btnProject.Text = "Show Projects";
            btnProject.UseVisualStyleBackColor = true;
            btnProject.Click += btnProject_Click;
            // 
            // btnProfessional
            // 
            btnProfessional.Font = new Font("Segoe UI", 11F);
            btnProfessional.Location = new Point(672, 16);
            btnProfessional.Name = "btnProfessional";
            btnProfessional.Size = new Size(186, 58);
            btnProfessional.TabIndex = 2;
            btnProfessional.Text = "Show Professionals";
            btnProfessional.UseVisualStyleBackColor = true;
            btnProfessional.Click += btnProfessional_Click;
            // 
            // btnEquipment
            // 
            btnEquipment.Font = new Font("Segoe UI", 11F);
            btnEquipment.Location = new Point(937, 16);
            btnEquipment.Name = "btnEquipment";
            btnEquipment.Size = new Size(172, 58);
            btnEquipment.TabIndex = 3;
            btnEquipment.Text = "Show Equipments";
            btnEquipment.UseVisualStyleBackColor = true;
            btnEquipment.Click += btnEquipment_Click;
            // 
            // btnStudio
            // 
            btnStudio.Font = new Font("Segoe UI", 11F);
            btnStudio.Location = new Point(1188, 16);
            btnStudio.Name = "btnStudio";
            btnStudio.Size = new Size(159, 58);
            btnStudio.TabIndex = 4;
            btnStudio.Text = "Show Studios";
            btnStudio.UseVisualStyleBackColor = true;
            btnStudio.Click += btnStudio_Click;
            // 
            // btnSession
            // 
            btnSession.Font = new Font("Segoe UI", 11F);
            btnSession.Location = new Point(424, 120);
            btnSession.Name = "btnSession";
            btnSession.Size = new Size(159, 58);
            btnSession.TabIndex = 5;
            btnSession.Text = "Show Sessions";
            btnSession.UseVisualStyleBackColor = true;
            btnSession.Click += btnSession_Click;
            // 
            // btnAssignment
            // 
            btnAssignment.Font = new Font("Segoe UI", 11F);
            btnAssignment.Location = new Point(672, 120);
            btnAssignment.Name = "btnAssignment";
            btnAssignment.Size = new Size(180, 58);
            btnAssignment.TabIndex = 6;
            btnAssignment.Text = "Show Assignments";
            btnAssignment.UseVisualStyleBackColor = true;
            btnAssignment.Click += btnAssignment_Click;
            // 
            // btnStaffedBy
            // 
            btnStaffedBy.Font = new Font("Segoe UI", 11F);
            btnStaffedBy.Location = new Point(937, 120);
            btnStaffedBy.Name = "btnStaffedBy";
            btnStaffedBy.Size = new Size(159, 58);
            btnStaffedBy.TabIndex = 7;
            btnStaffedBy.Text = "Show Staffed By";
            btnStaffedBy.UseVisualStyleBackColor = true;
            btnStaffedBy.Click += btnStaffedBy_Click;
            // 
            // btnProfSkill
            // 
            btnProfSkill.Font = new Font("Segoe UI", 11F);
            btnProfSkill.Location = new Point(1160, 120);
            btnProfSkill.Name = "btnProfSkill";
            btnProfSkill.Size = new Size(236, 58);
            btnProfSkill.TabIndex = 8;
            btnProfSkill.Text = "Show Professional Skills";
            btnProfSkill.UseVisualStyleBackColor = true;
            btnProfSkill.Click += btnProfSkill_Click;
            // 
            // panel2
            // 
            panel2.BackgroundImage = (Image)resources.GetObject("panel2.BackgroundImage");
            panel2.BackgroundImageLayout = ImageLayout.Stretch;
            panel2.Controls.Add(btnProject);
            panel2.Controls.Add(btnProfSkill);
            panel2.Controls.Add(btnProfessional);
            panel2.Controls.Add(btnEquipment);
            panel2.Controls.Add(btnStaffedBy);
            panel2.Controls.Add(btnStudio);
            panel2.Controls.Add(btnAssignment);
            panel2.Controls.Add(btnSession);
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(1833, 226);
            panel2.TabIndex = 10;
            // 
            // ViewTablesForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1833, 838);
            Controls.Add(panel2);
            Controls.Add(dataGridView1);
            Name = "ViewTablesForm";
            Text = "ViewTablesForm";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            panel2.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dataGridView1;
        private Button btnProject;
        private Button btnProfessional;
        private Button btnEquipment;
        private Button btnStudio;
        private Button btnSession;
        private Button btnAssignment;
        private Button btnStaffedBy;
        private Button btnProfSkill;
        private Panel panel2;
    }
}