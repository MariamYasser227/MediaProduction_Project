namespace MediaProduction.Forms
{
    partial class ManageDataForm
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
            txtProjID = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            txtProjTitle = new TextBox();
            label4 = new Label();
            txtProjBudget = new TextBox();
            label5 = new Label();
            txtProjDeadline = new TextBox();
            btnInsertProject = new Button();
            btnUpdateProject = new Button();
            btnDeleteProject = new Button();
            btnDeleteProfessional = new Button();
            btnUpdateProfessional = new Button();
            btnInsertProfessional = new Button();
            label7 = new Label();
            txtProfTotal = new TextBox();
            label8 = new Label();
            txtProfName = new TextBox();
            label9 = new Label();
            label10 = new Label();
            txtProfID = new TextBox();
            btnDeleteEquipment = new Button();
            btnUpdateEquipment = new Button();
            btnInsertEquipment = new Button();
            label12 = new Label();
            txtEquipType = new TextBox();
            label13 = new Label();
            label14 = new Label();
            txtEquipSerial = new TextBox();
            btnDeleteStudio = new Button();
            btnUpdateStudio = new Button();
            btnInsertStudio = new Button();
            label16 = new Label();
            txtStudioWing = new TextBox();
            label17 = new Label();
            txtStudioType = new TextBox();
            label18 = new Label();
            label19 = new Label();
            txtStudioID = new TextBox();
            SuspendLayout();
            // 
            // txtProjID
            // 
            txtProjID.Location = new Point(92, 50);
            txtProjID.Margin = new Padding(4);
            txtProjID.Name = "txtProjID";
            txtProjID.Size = new Size(170, 34);
            txtProjID.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10F);
            label1.Location = new Point(-5, 58);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(89, 23);
            label1.TabIndex = 1;
            label1.Text = "Project ID:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(-5, 12);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(73, 28);
            label2.TabIndex = 2;
            label2.Text = "Project";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10F);
            label3.Location = new Point(-5, 100);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(46, 23);
            label3.TabIndex = 4;
            label3.Text = "Title:";
            // 
            // txtProjTitle
            // 
            txtProjTitle.Location = new Point(92, 92);
            txtProjTitle.Margin = new Padding(4);
            txtProjTitle.Name = "txtProjTitle";
            txtProjTitle.Size = new Size(170, 34);
            txtProjTitle.TabIndex = 3;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10F);
            label4.Location = new Point(-5, 142);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(69, 23);
            label4.TabIndex = 6;
            label4.Text = "Budget:";
            // 
            // txtProjBudget
            // 
            txtProjBudget.Location = new Point(92, 134);
            txtProjBudget.Margin = new Padding(4);
            txtProjBudget.Name = "txtProjBudget";
            txtProjBudget.Size = new Size(170, 34);
            txtProjBudget.TabIndex = 5;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 10F);
            label5.Location = new Point(-5, 184);
            label5.Margin = new Padding(4, 0, 4, 0);
            label5.Name = "label5";
            label5.Size = new Size(86, 23);
            label5.TabIndex = 8;
            label5.Text = "Deadline :";
            // 
            // txtProjDeadline
            // 
            txtProjDeadline.Location = new Point(92, 176);
            txtProjDeadline.Margin = new Padding(4);
            txtProjDeadline.Name = "txtProjDeadline";
            txtProjDeadline.Size = new Size(170, 34);
            txtProjDeadline.TabIndex = 7;
            // 
            // btnInsertProject
            // 
            btnInsertProject.Location = new Point(293, 12);
            btnInsertProject.Name = "btnInsertProject";
            btnInsertProject.Size = new Size(159, 39);
            btnInsertProject.TabIndex = 9;
            btnInsertProject.Text = "Insert Project";
            btnInsertProject.UseVisualStyleBackColor = true;
            btnInsertProject.Click += btnInsertProject_Click;
            // 
            // btnUpdateProject
            // 
            btnUpdateProject.Location = new Point(293, 58);
            btnUpdateProject.Name = "btnUpdateProject";
            btnUpdateProject.Size = new Size(159, 39);
            btnUpdateProject.TabIndex = 10;
            btnUpdateProject.Text = "Update Budget";
            btnUpdateProject.UseVisualStyleBackColor = true;
            btnUpdateProject.Click += btnUpdateProject_Click;
            // 
            // btnDeleteProject
            // 
            btnDeleteProject.Location = new Point(293, 103);
            btnDeleteProject.Name = "btnDeleteProject";
            btnDeleteProject.Size = new Size(159, 39);
            btnDeleteProject.TabIndex = 11;
            btnDeleteProject.Text = "Delete Project";
            btnDeleteProject.UseVisualStyleBackColor = true;
            btnDeleteProject.Click += btnDeleteProject_Click;
            // 
            // btnDeleteProfessional
            // 
            btnDeleteProfessional.Location = new Point(321, 376);
            btnDeleteProfessional.Name = "btnDeleteProfessional";
            btnDeleteProfessional.Size = new Size(207, 39);
            btnDeleteProfessional.TabIndex = 23;
            btnDeleteProfessional.Text = "Delete Professional";
            btnDeleteProfessional.UseVisualStyleBackColor = true;
            btnDeleteProfessional.Click += btnDeleteProfessional_Click;
            // 
            // btnUpdateProfessional
            // 
            btnUpdateProfessional.Location = new Point(321, 331);
            btnUpdateProfessional.Name = "btnUpdateProfessional";
            btnUpdateProfessional.Size = new Size(207, 39);
            btnUpdateProfessional.TabIndex = 22;
            btnUpdateProfessional.Text = "Update Professional";
            btnUpdateProfessional.UseVisualStyleBackColor = true;
            btnUpdateProfessional.Click += btnUpdateProfessional_Click;
            // 
            // btnInsertProfessional
            // 
            btnInsertProfessional.Location = new Point(321, 285);
            btnInsertProfessional.Name = "btnInsertProfessional";
            btnInsertProfessional.Size = new Size(207, 39);
            btnInsertProfessional.TabIndex = 21;
            btnInsertProfessional.Text = "Insert Professional";
            btnInsertProfessional.UseVisualStyleBackColor = true;
            btnInsertProfessional.Click += btnInsertProfessional_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 10F);
            label7.Location = new Point(-5, 415);
            label7.Margin = new Padding(4, 0, 4, 0);
            label7.Name = "label7";
            label7.Size = new Size(115, 23);
            label7.TabIndex = 18;
            label7.Text = "Total Projects:";
            // 
            // txtProfTotal
            // 
            txtProfTotal.Location = new Point(130, 407);
            txtProfTotal.Margin = new Padding(4);
            txtProfTotal.Name = "txtProfTotal";
            txtProfTotal.Size = new Size(170, 34);
            txtProfTotal.TabIndex = 17;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 10F);
            label8.Location = new Point(-5, 373);
            label8.Margin = new Padding(4, 0, 4, 0);
            label8.Name = "label8";
            label8.Size = new Size(60, 23);
            label8.TabIndex = 16;
            label8.Text = "Name:";
            // 
            // txtProfName
            // 
            txtProfName.Location = new Point(130, 365);
            txtProfName.Margin = new Padding(4);
            txtProfName.Name = "txtProfName";
            txtProfName.Size = new Size(170, 34);
            txtProfName.TabIndex = 15;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(-5, 285);
            label9.Margin = new Padding(4, 0, 4, 0);
            label9.Name = "label9";
            label9.Size = new Size(117, 28);
            label9.TabIndex = 14;
            label9.Text = "Professional";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 10F);
            label10.Location = new Point(-5, 331);
            label10.Margin = new Padding(4, 0, 4, 0);
            label10.Name = "label10";
            label10.Size = new Size(127, 23);
            label10.TabIndex = 13;
            label10.Text = "Professional ID:";
            // 
            // txtProfID
            // 
            txtProfID.Location = new Point(130, 323);
            txtProfID.Margin = new Padding(4);
            txtProfID.Name = "txtProfID";
            txtProfID.Size = new Size(170, 34);
            txtProfID.TabIndex = 12;
            // 
            // btnDeleteEquipment
            // 
            btnDeleteEquipment.Location = new Point(1107, 97);
            btnDeleteEquipment.Name = "btnDeleteEquipment";
            btnDeleteEquipment.Size = new Size(185, 39);
            btnDeleteEquipment.TabIndex = 35;
            btnDeleteEquipment.Text = "Delete Equipment";
            btnDeleteEquipment.UseVisualStyleBackColor = true;
            btnDeleteEquipment.Click += btnDeleteEquipment_Click;
            // 
            // btnUpdateEquipment
            // 
            btnUpdateEquipment.Location = new Point(1107, 54);
            btnUpdateEquipment.Name = "btnUpdateEquipment";
            btnUpdateEquipment.Size = new Size(185, 39);
            btnUpdateEquipment.TabIndex = 34;
            btnUpdateEquipment.Text = "Update Type";
            btnUpdateEquipment.UseVisualStyleBackColor = true;
            btnUpdateEquipment.Click += btnUpdateEquipment_Click;
            // 
            // btnInsertEquipment
            // 
            btnInsertEquipment.Location = new Point(1107, 9);
            btnInsertEquipment.Name = "btnInsertEquipment";
            btnInsertEquipment.Size = new Size(185, 39);
            btnInsertEquipment.TabIndex = 33;
            btnInsertEquipment.Text = "Insert Equipment";
            btnInsertEquipment.UseVisualStyleBackColor = true;
            btnInsertEquipment.Click += btnInsertEquipment_Click;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI", 10F);
            label12.Location = new Point(774, 97);
            label12.Margin = new Padding(4, 0, 4, 0);
            label12.Name = "label12";
            label12.Size = new Size(137, 23);
            label12.TabIndex = 28;
            label12.Text = "Equipment Type:";
            // 
            // txtEquipType
            // 
            txtEquipType.Location = new Point(919, 89);
            txtEquipType.Margin = new Padding(4);
            txtEquipType.Name = "txtEquipType";
            txtEquipType.Size = new Size(170, 34);
            txtEquipType.TabIndex = 27;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(774, 9);
            label13.Margin = new Padding(4, 0, 4, 0);
            label13.Name = "label13";
            label13.Size = new Size(107, 28);
            label13.TabIndex = 26;
            label13.Text = "Equipment";
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Font = new Font("Segoe UI", 10F);
            label14.Location = new Point(774, 55);
            label14.Margin = new Padding(4, 0, 4, 0);
            label14.Name = "label14";
            label14.Size = new Size(123, 23);
            label14.TabIndex = 25;
            label14.Text = "Serial Number:";
            // 
            // txtEquipSerial
            // 
            txtEquipSerial.Location = new Point(919, 50);
            txtEquipSerial.Margin = new Padding(4);
            txtEquipSerial.Name = "txtEquipSerial";
            txtEquipSerial.Size = new Size(170, 34);
            txtEquipSerial.TabIndex = 24;
            // 
            // btnDeleteStudio
            // 
            btnDeleteStudio.Location = new Point(1086, 373);
            btnDeleteStudio.Name = "btnDeleteStudio";
            btnDeleteStudio.Size = new Size(159, 39);
            btnDeleteStudio.TabIndex = 47;
            btnDeleteStudio.Text = "Delete Studio";
            btnDeleteStudio.UseVisualStyleBackColor = true;
            btnDeleteStudio.Click += btnDeleteStudio_Click;
            // 
            // btnUpdateStudio
            // 
            btnUpdateStudio.Location = new Point(1086, 328);
            btnUpdateStudio.Name = "btnUpdateStudio";
            btnUpdateStudio.Size = new Size(159, 39);
            btnUpdateStudio.TabIndex = 46;
            btnUpdateStudio.Text = "Update Wing";
            btnUpdateStudio.UseVisualStyleBackColor = true;
            // 
            // btnInsertStudio
            // 
            btnInsertStudio.Location = new Point(1086, 282);
            btnInsertStudio.Name = "btnInsertStudio";
            btnInsertStudio.Size = new Size(159, 39);
            btnInsertStudio.TabIndex = 45;
            btnInsertStudio.Text = "Insert Studio";
            btnInsertStudio.UseVisualStyleBackColor = true;
            btnInsertStudio.Click += btnInsertStudio_Click;
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Font = new Font("Segoe UI", 10F);
            label16.Location = new Point(774, 412);
            label16.Margin = new Padding(4, 0, 4, 0);
            label16.Name = "label16";
            label16.Size = new Size(54, 23);
            label16.TabIndex = 42;
            label16.Text = "Wing:";
            // 
            // txtStudioWing
            // 
            txtStudioWing.Location = new Point(882, 407);
            txtStudioWing.Margin = new Padding(4);
            txtStudioWing.Name = "txtStudioWing";
            txtStudioWing.Size = new Size(170, 34);
            txtStudioWing.TabIndex = 41;
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.Font = new Font("Segoe UI", 10F);
            label17.Location = new Point(774, 370);
            label17.Margin = new Padding(4, 0, 4, 0);
            label17.Name = "label17";
            label17.Size = new Size(102, 23);
            label17.TabIndex = 40;
            label17.Text = "Studio Type:";
            // 
            // txtStudioType
            // 
            txtStudioType.Location = new Point(882, 362);
            txtStudioType.Margin = new Padding(4);
            txtStudioType.Name = "txtStudioType";
            txtStudioType.Size = new Size(170, 34);
            txtStudioType.TabIndex = 39;
            // 
            // label18
            // 
            label18.AutoSize = true;
            label18.Location = new Point(774, 282);
            label18.Margin = new Padding(4, 0, 4, 0);
            label18.Name = "label18";
            label18.Size = new Size(69, 28);
            label18.TabIndex = 38;
            label18.Text = "Studio";
            // 
            // label19
            // 
            label19.AutoSize = true;
            label19.Font = new Font("Segoe UI", 10F);
            label19.Location = new Point(774, 328);
            label19.Margin = new Padding(4, 0, 4, 0);
            label19.Name = "label19";
            label19.Size = new Size(84, 23);
            label19.TabIndex = 37;
            label19.Text = "Studio ID:";
            // 
            // txtStudioID
            // 
            txtStudioID.Location = new Point(882, 320);
            txtStudioID.Margin = new Padding(4);
            txtStudioID.Name = "txtStudioID";
            txtStudioID.Size = new Size(170, 34);
            txtStudioID.TabIndex = 36;
            // 
            // ManageDataForm
            // 
            AutoScaleDimensions = new SizeF(11F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1792, 1015);
            Controls.Add(btnDeleteStudio);
            Controls.Add(btnUpdateStudio);
            Controls.Add(btnInsertStudio);
            Controls.Add(label16);
            Controls.Add(txtStudioWing);
            Controls.Add(label17);
            Controls.Add(txtStudioType);
            Controls.Add(label18);
            Controls.Add(label19);
            Controls.Add(txtStudioID);
            Controls.Add(btnDeleteEquipment);
            Controls.Add(btnUpdateEquipment);
            Controls.Add(btnInsertEquipment);
            Controls.Add(label12);
            Controls.Add(txtEquipType);
            Controls.Add(label13);
            Controls.Add(label14);
            Controls.Add(txtEquipSerial);
            Controls.Add(btnDeleteProfessional);
            Controls.Add(btnUpdateProfessional);
            Controls.Add(btnInsertProfessional);
            Controls.Add(label7);
            Controls.Add(txtProfTotal);
            Controls.Add(label8);
            Controls.Add(txtProfName);
            Controls.Add(label9);
            Controls.Add(label10);
            Controls.Add(txtProfID);
            Controls.Add(btnDeleteProject);
            Controls.Add(btnUpdateProject);
            Controls.Add(btnInsertProject);
            Controls.Add(label5);
            Controls.Add(txtProjDeadline);
            Controls.Add(label4);
            Controls.Add(txtProjBudget);
            Controls.Add(label3);
            Controls.Add(txtProjTitle);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtProjID);
            Font = new Font("Segoe UI", 12F);
            Margin = new Padding(4);
            Name = "ManageDataForm";
            Text = "ManageDataForm";
            Click += btnUpdateStudio_Click;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.TextBox txtProjID;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtProjTitle;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtProjBudget;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtProjDeadline;
        private System.Windows.Forms.Button btnInsertProject;
        private System.Windows.Forms.Button btnUpdateProject;
        private System.Windows.Forms.Button btnDeleteProject;
        private System.Windows.Forms.Button btnDeleteProfessional;
        private System.Windows.Forms.Button btnUpdateProfessional;
        private System.Windows.Forms.Button btnInsertProfessional;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtProfTotal;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txtProfName;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox txtProfID;
        private System.Windows.Forms.Button btnDeleteEquipment;
        private System.Windows.Forms.Button btnUpdateEquipment;
        private System.Windows.Forms.Button btnInsertEquipment;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.TextBox txtEquipType;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.TextBox txtEquipSerial;
        private System.Windows.Forms.Button btnDeleteStudio;
        private System.Windows.Forms.Button btnUpdateStudio;
        private System.Windows.Forms.Button btnInsertStudio;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.TextBox txtStudioWing;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.TextBox txtStudioType;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.TextBox txtStudioID;
    }
}