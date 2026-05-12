namespace MediaProduction.Forms
{
    partial class InquiriesForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(InquiriesForm));
            btnInquiry1 = new Button();
            btnInquiry2 = new Button();
            btnInquiry3 = new Button();
            btnInquiry4 = new Button();
            btnInquiry5 = new Button();
            btnInquiry6 = new Button();
            panel1 = new Panel();
            dgvInquiries = new DataGridView();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvInquiries).BeginInit();
            SuspendLayout();
            // 
            // btnInquiry1
            // 
            btnInquiry1.Font = new Font("Segoe UI", 11F);
            btnInquiry1.Location = new Point(369, 12);
            btnInquiry1.Name = "btnInquiry1";
            btnInquiry1.Size = new Size(217, 71);
            btnInquiry1.TabIndex = 0;
            btnInquiry1.Text = "Most Demanded Skill";
            btnInquiry1.UseVisualStyleBackColor = true;
            btnInquiry1.Click += btnInquiry1_Click;
            // 
            // btnInquiry2
            // 
            btnInquiry2.Font = new Font("Segoe UI", 11F);
            btnInquiry2.Location = new Point(807, 12);
            btnInquiry2.Name = "btnInquiry2";
            btnInquiry2.Size = new Size(185, 71);
            btnInquiry2.TabIndex = 1;
            btnInquiry2.Text = "Inactive Projects";
            btnInquiry2.UseVisualStyleBackColor = true;
            btnInquiry2.Click += btnInquiry2_Click;
            // 
            // btnInquiry3
            // 
            btnInquiry3.Font = new Font("Segoe UI", 11F);
            btnInquiry3.Location = new Point(1191, 12);
            btnInquiry3.Name = "btnInquiry3";
            btnInquiry3.Size = new Size(179, 71);
            btnInquiry3.TabIndex = 2;
            btnInquiry3.Text = "Top Professional";
            btnInquiry3.UseVisualStyleBackColor = true;
            btnInquiry3.Click += btnInquiry3_Click;
            // 
            // btnInquiry4
            // 
            btnInquiry4.Font = new Font("Segoe UI", 11F);
            btnInquiry4.Location = new Point(386, 134);
            btnInquiry4.Name = "btnInquiry4";
            btnInquiry4.RightToLeft = RightToLeft.No;
            btnInquiry4.Size = new Size(181, 71);
            btnInquiry4.TabIndex = 3;
            btnInquiry4.Text = "Available Studios";
            btnInquiry4.UseVisualStyleBackColor = true;
            btnInquiry4.Click += btnInquiry4_Click;
            // 
            // btnInquiry5
            // 
            btnInquiry5.Font = new Font("Segoe UI", 11F);
            btnInquiry5.Location = new Point(807, 134);
            btnInquiry5.Name = "btnInquiry5";
            btnInquiry5.Size = new Size(185, 71);
            btnInquiry5.TabIndex = 4;
            btnInquiry5.Text = "Equipment Usage";
            btnInquiry5.UseVisualStyleBackColor = true;
            btnInquiry5.Click += btnInquiry5_Click;
            // 
            // btnInquiry6
            // 
            btnInquiry6.Font = new Font("Segoe UI", 11F);
            btnInquiry6.Location = new Point(1158, 134);
            btnInquiry6.Name = "btnInquiry6";
            btnInquiry6.Size = new Size(245, 71);
            btnInquiry6.TabIndex = 5;
            btnInquiry6.Text = "Professionals Workload";
            btnInquiry6.UseVisualStyleBackColor = true;
            btnInquiry6.Click += btnInquiry6_Click;
            // 
            // panel1
            // 
            panel1.BackgroundImage = (Image)resources.GetObject("panel1.BackgroundImage");
            panel1.BackgroundImageLayout = ImageLayout.Stretch;
            panel1.Controls.Add(btnInquiry1);
            panel1.Controls.Add(btnInquiry6);
            panel1.Controls.Add(btnInquiry2);
            panel1.Controls.Add(btnInquiry5);
            panel1.Controls.Add(btnInquiry3);
            panel1.Controls.Add(btnInquiry4);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1826, 219);
            panel1.TabIndex = 6;
            // 
            // dgvInquiries
            // 
            dgvInquiries.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvInquiries.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvInquiries.BackgroundColor = SystemColors.ActiveBorder;
            dgvInquiries.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvInquiries.Location = new Point(0, 220);
            dgvInquiries.Margin = new Padding(20);
            dgvInquiries.Name = "dgvInquiries";
            dgvInquiries.RowHeadersWidth = 51;
            dgvInquiries.Size = new Size(1826, 562);
            dgvInquiries.TabIndex = 7;
            // 
            // InquiriesForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1826, 775);
            Controls.Add(dgvInquiries);
            Controls.Add(panel1);
            Name = "InquiriesForm";
            Text = "InquiriesForm";
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvInquiries).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button btnInquiry1;
        private Button btnInquiry2;
        private Button btnInquiry3;
        private Button btnInquiry4;
        private Button btnInquiry5;
        private Button btnInquiry6;
        private Panel panel1;
        private DataGridView dgvInquiries;
    }
}