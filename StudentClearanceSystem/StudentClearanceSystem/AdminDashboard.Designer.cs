namespace StudentClearanceSystem
{
    partial class AdminDashboard
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AdminDashboard));
            panel1 = new Panel();
            pictureBox1 = new PictureBox();
            label4 = new Label();
            label1 = new Label();
            label3 = new Label();
            label2 = new Label();
            devAdmin = new DataGridView();
            colStudentID = new DataGridViewTextBoxColumn();
            colStudentName = new DataGridViewTextBoxColumn();
            colProgram = new DataGridViewTextBoxColumn();
            colDepartment = new DataGridViewTextBoxColumn();
            colAdminStatus = new DataGridViewTextBoxColumn();
            colDateRequested = new DataGridViewTextBoxColumn();
            colAdminApprove = new DataGridViewButtonColumn();
            colAdminReject = new DataGridViewButtonColumn();
            button1 = new Button();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)devAdmin).BeginInit();
            SuspendLayout();
            // panel1
            panel1.BackColor = SystemColors.MenuHighlight;
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(843, 175);
            panel1.TabIndex = 3;
            panel1.Paint += panel1_Paint;
            // pictureBox1
            pictureBox1.BackColor = Color.Transparent;
            pictureBox1.Image = (System.Drawing.Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(12, -7);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(88, 82);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 3;
            pictureBox1.TabStop = false;
            // label4
            label4.AutoSize = true;
            label4.ForeColor = Color.White;
            label4.Location = new Point(25, 124);
            label4.Name = "label4";
            label4.Size = new Size(233, 30);
            label4.TabIndex = 1;
            label4.Text = "Secure portal for students, instructors, and \r\nadministrators";
            // label1
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(106, 9);
            label1.Name = "label1";
            label1.Size = new Size(233, 34);
            label1.TabIndex = 0;
            label1.Text = "University of Cebu – Lapu-Lapu and \r\nMandaue";
            // label3
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.White;
            label3.Location = new Point(25, 78);
            label3.Name = "label3";
            label3.Size = new Size(179, 46);
            label3.TabIndex = 0;
            label3.Text = "Student Clearance\r\nManagement System\r\n";
            // label2
            label2.AutoSize = true;
            label2.ForeColor = Color.White;
            label2.Location = new Point(106, 43);
            label2.Name = "label2";
            label2.Size = new Size(206, 45);
            label2.TabIndex = 2;
            label2.Text = "A.C. Cortes Ave., Mandaue City, Cebu\r\n\r\n\r\n";
            // devAdmin
            devAdmin.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            devAdmin.Columns.AddRange(new DataGridViewColumn[] { colStudentID, colStudentName, colProgram, colDepartment, colAdminStatus, colDateRequested, colAdminApprove, colAdminReject });
            devAdmin.Location = new Point(0, 173);
            devAdmin.Name = "devAdmin";
            devAdmin.Size = new Size(843, 241);
            devAdmin.TabIndex = 4;
            devAdmin.CellContentClick += devAdmin_CellContentClick;
            // colStudentID
            colStudentID.HeaderText = "Student ID";
            colStudentID.Name = "colStudentID";
            // colStudentName
            colStudentName.HeaderText = "Full Name";
            colStudentName.Name = "colStudentName";
            // colProgram
            colProgram.HeaderText = "Program";
            colProgram.Name = "colProgram";
            // colDepartment
            colDepartment.HeaderText = "Department";
            colDepartment.Name = "colDepartment";
            // colAdminStatus
            colAdminStatus.HeaderText = "Status";
            colAdminStatus.Name = "colAdminStatus";
            // colDateRequested
            colDateRequested.HeaderText = "Date Requested";
            colDateRequested.Name = "colDateRequested";
            // colAdminApprove
            colAdminApprove.HeaderText = "Approve";
            colAdminApprove.Name = "colAdminApprove";
            colAdminApprove.Text = "Approve";
            colAdminApprove.UseColumnTextForButtonValue = true;
            // colAdminReject
            colAdminReject.HeaderText = "Reject";
            colAdminReject.Name = "colAdminReject";
            colAdminReject.Text = "Reject";
            colAdminReject.UseColumnTextForButtonValue = true;
            // button1
            button1.Location = new Point(372, 420);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 5;
            button1.Text = "Logout";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // AdminDashboard
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(843, 450);
            Controls.Add(button1);
            Controls.Add(devAdmin);
            Controls.Add(panel1);
            Name = "AdminDashboard";
            Text = "AdminDashboard";
            Load += AdminDashboard_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)devAdmin).EndInit();
            ResumeLayout(false);
        }

        private Panel panel1;
        private PictureBox pictureBox1;
        private Label label4;
        private Label label1;
        private Label label3;
        private Label label2;
        private DataGridView devAdmin;
        private DataGridViewTextBoxColumn colStudentID;
        private DataGridViewTextBoxColumn colStudentName;
        private DataGridViewTextBoxColumn colProgram;
        private DataGridViewTextBoxColumn colDepartment;
        private DataGridViewTextBoxColumn colAdminStatus;
        private DataGridViewTextBoxColumn colDateRequested;
        private DataGridViewButtonColumn colAdminApprove;
        private DataGridViewButtonColumn colAdminReject;
        private Button button1;
    }
}