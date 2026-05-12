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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainDashboard));
            btnManageData = new Button();
            btnViewTables = new Button();
            btnViewInquiries = new Button();
            panel1 = new Panel();
            panel2 = new Panel();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            pictureBox1 = new PictureBox();
            imageList1 = new ImageList(components);
            fontDialog1 = new FontDialog();
            fontDialog2 = new FontDialog();
            label1 = new Label();
            label2 = new Label();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // btnManageData
            // 
            btnManageData.BackColor = Color.DarkGray;
            btnManageData.FlatStyle = FlatStyle.Flat;
            btnManageData.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnManageData.ForeColor = SystemColors.ButtonHighlight;
            btnManageData.Location = new Point(87, 70);
            btnManageData.Name = "btnManageData";
            btnManageData.Size = new Size(185, 65);
            btnManageData.TabIndex = 0;
            btnManageData.Text = "Data Management";
            btnManageData.UseVisualStyleBackColor = false;
            // 
            // btnViewTables
            // 
            btnViewTables.BackColor = Color.DarkGray;
            btnViewTables.FlatStyle = FlatStyle.Flat;
            btnViewTables.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnViewTables.ForeColor = SystemColors.ButtonHighlight;
            btnViewTables.Location = new Point(433, 70);
            btnViewTables.Name = "btnViewTables";
            btnViewTables.Size = new Size(178, 65);
            btnViewTables.TabIndex = 1;
            btnViewTables.Text = "Database Explorer";
            btnViewTables.UseVisualStyleBackColor = false;
            // 
            // btnViewInquiries
            // 
            btnViewInquiries.BackColor = Color.DarkGray;
            btnViewInquiries.FlatStyle = FlatStyle.Flat;
            btnViewInquiries.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnViewInquiries.ForeColor = SystemColors.ButtonHighlight;
            btnViewInquiries.Location = new Point(782, 70);
            btnViewInquiries.Name = "btnViewInquiries";
            btnViewInquiries.Size = new Size(194, 65);
            btnViewInquiries.TabIndex = 2;
            btnViewInquiries.Text = "Advanced Analytics";
            btnViewInquiries.UseVisualStyleBackColor = false;
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panel1.BackColor = Color.Transparent;
            panel1.Controls.Add(btnViewInquiries);
            panel1.Controls.Add(btnManageData);
            panel1.Controls.Add(btnViewTables);
            panel1.Location = new Point(464, 407);
            panel1.Name = "panel1";
            panel1.Size = new Size(1077, 208);
            panel1.TabIndex = 3;
            // 
            // panel2
            // 
            panel2.BackColor = Color.Transparent;
            panel2.BorderStyle = BorderStyle.FixedSingle;
            panel2.Controls.Add(label8);
            panel2.Controls.Add(label7);
            panel2.Controls.Add(label6);
            panel2.Controls.Add(label5);
            panel2.Controls.Add(label4);
            panel2.Controls.Add(label3);
            panel2.Controls.Add(pictureBox1);
            panel2.Dock = DockStyle.Left;
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(254, 755);
            panel2.TabIndex = 5;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.BackColor = Color.Transparent;
            label8.Font = new Font("Segoe UI Black", 13.8F, FontStyle.Bold | FontStyle.Underline, GraphicsUnit.Point, 0);
            label8.ForeColor = SystemColors.ButtonHighlight;
            label8.Location = new Point(26, 241);
            label8.Name = "label8";
            label8.Size = new Size(190, 31);
            label8.TabIndex = 12;
            label8.Text = "Team Members";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.BackColor = Color.Transparent;
            label7.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.ForeColor = SystemColors.ButtonShadow;
            label7.Location = new Point(30, 445);
            label7.Name = "label7";
            label7.Size = new Size(208, 56);
            label7.TabIndex = 11;
            label7.Text = "• Abdelrahman Sayed\r\n\r\n";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.Transparent;
            label6.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = SystemColors.ButtonShadow;
            label6.Location = new Point(30, 406);
            label6.Name = "label6";
            label6.Size = new Size(181, 56);
            label6.TabIndex = 10;
            label6.Text = "• Kamel Mohamed\r\n\r\n";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.Transparent;
            label5.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = SystemColors.ButtonShadow;
            label5.Location = new Point(27, 362);
            label5.Name = "label5";
            label5.Size = new Size(184, 56);
            label5.TabIndex = 9;
            label5.Text = "• Abdelaziz Ahmed\r\n\r\n";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = SystemColors.ButtonShadow;
            label4.Location = new Point(27, 322);
            label4.Name = "label4";
            label4.Size = new Size(162, 84);
            label4.TabIndex = 8;
            label4.Text = "• Habiba Ahmed\r\n\r\n\r\n";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = SystemColors.ButtonShadow;
            label3.ImageAlign = ContentAlignment.MiddleLeft;
            label3.Location = new Point(27, 280);
            label3.Name = "label3";
            label3.Size = new Size(156, 56);
            label3.TabIndex = 7;
            label3.Text = "• Mariam Yasser\r\n\r\n";
            label3.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.Transparent;
            pictureBox1.BackgroundImage = Properties.Resources.ChatGPT_Image_May_12__2026__04_25_49_PM;
            pictureBox1.BackgroundImageLayout = ImageLayout.Center;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.InitialImage = Properties.Resources.ChatGPT_Image_May_12__2026__04_25_49_PM;
            pictureBox1.Location = new Point(-138, -118);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(527, 477);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // imageList1
            // 
            imageList1.ColorDepth = ColorDepth.Depth32Bit;
            imageList1.ImageStream = (ImageListStreamer)resources.GetObject("imageList1.ImageStream");
            imageList1.TransparentColor = Color.Transparent;
            imageList1.Images.SetKeyName(0, "ChatGPT Image May 12, 2026, 04_25_49 PM.png");
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 28.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ButtonHighlight;
            label1.Location = new Point(556, 133);
            label1.Name = "label1";
            label1.Size = new Size(896, 62);
            label1.TabIndex = 6;
            label1.Text = "Media Production Management System";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.FlatStyle = FlatStyle.Flat;
            label2.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.ControlDark;
            label2.Location = new Point(859, 219);
            label2.Name = "label2";
            label2.Size = new Size(277, 54);
            label2.TabIndex = 7;
            label2.Text = "Control Panel";
            // 
            // MainDashboard
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveBorder;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1838, 755);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "MainDashboard";
            Text = "Form1";
            panel1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnManageData;
        private Button btnViewTables;
        private Button btnViewInquiries;
        private Panel panel1;
        private Panel panel2;
        private PictureBox pictureBox1;
        private ImageList imageList1;
        private FontDialog fontDialog1;
        private FontDialog fontDialog2;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label7;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label8;
    }
}