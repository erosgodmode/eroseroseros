namespace StudentClearanceSystem
{
    partial class StudentDashboard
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(StudentDashboard));
            panel1 = new Panel();
            pictureBox1 = new PictureBox();
            label4 = new Label();
            label1 = new Label();
            label3 = new Label();
            label2 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            button1 = new Button();
            panel2 = new Panel();
            lblProgress = new Label();
            label8 = new Label();
            panelPhase1 = new Panel();
            label9 = new Label();
            devSubjects = new DataGridView();
            colSubjectCode = new DataGridViewTextBoxColumn();
            colSubjectName = new DataGridViewTextBoxColumn();
            colInstructor = new DataGridViewTextBoxColumn();
            colSubmit = new DataGridViewButtonColumn();
            colStatus = new DataGridViewTextBoxColumn();
            devDepartments = new DataGridView();
            colDepartment = new DataGridViewTextBoxColumn();
            colDeptStatus = new DataGridViewTextBoxColumn();
            colApprove = new DataGridViewButtonColumn();
            panelPhase2 = new Panel();
            label10 = new Label();
            lblFullName = new Label();
            lblStudentID = new Label();
            lblProgram = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel2.SuspendLayout();
            panelPhase1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)devSubjects).BeginInit();
            ((System.ComponentModel.ISupportInitialize)devDepartments).BeginInit();
            panelPhase2.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.MenuHighlight;
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1078, 175);
            panel1.TabIndex = 1;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.Transparent;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(12, -7);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(88, 82);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 3;
            pictureBox1.TabStop = false;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.ForeColor = Color.White;
            label4.Location = new Point(25, 124);
            label4.Name = "label4";
            label4.Size = new Size(233, 30);
            label4.TabIndex = 1;
            label4.Text = "Secure portal for students, instructors, and \r\nadministrators";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(106, 9);
            label1.Name = "label1";
            label1.Size = new Size(233, 34);
            label1.TabIndex = 0;
            label1.Text = "University of Cebu – Lapu-Lapu and \r\nMandaue";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.White;
            label3.Location = new Point(25, 78);
            label3.Name = "label3";
            label3.Size = new Size(179, 46);
            label3.TabIndex = 0;
            label3.Text = "Student Clearance\r\nManagement System\r\n";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = Color.White;
            label2.Location = new Point(106, 43);
            label2.Name = "label2";
            label2.Size = new Size(206, 45);
            label2.TabIndex = 2;
            label2.Text = "A.C. Cortes Ave., Mandaue City, Cebu\r\n\r\n\r\n";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Verdana", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(21, 198);
            label5.Name = "label5";
            label5.Size = new Size(70, 16);
            label5.TabIndex = 3;
            label5.Text = "Full Name";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Verdana", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(21, 238);
            label6.Name = "label6";
            label6.Size = new Size(79, 16);
            label6.TabIndex = 4;
            label6.Text = "Student ID";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Verdana", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.Location = new Point(276, 238);
            label7.Name = "label7";
            label7.Size = new Size(60, 16);
            label7.TabIndex = 5;
            label7.Text = "Program";
            // 
            // button1
            // 
            button1.Location = new Point(991, 181);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 6;
            button1.Text = "Logout";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // panel2
            // 
            panel2.BackColor = SystemColors.ActiveBorder;
            panel2.Controls.Add(lblProgress);
            panel2.Controls.Add(label8);
            panel2.Location = new Point(0, 279);
            panel2.Name = "panel2";
            panel2.Size = new Size(1078, 62);
            panel2.TabIndex = 17;
            // 
            // lblProgress
            // 
            lblProgress.AutoSize = true;
            lblProgress.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblProgress.ForeColor = Color.Green;
            lblProgress.Location = new Point(157, 17);
            lblProgress.Name = "lblProgress";
            lblProgress.Size = new Size(38, 25);
            lblProgress.TabIndex = 1;
            lblProgress.Text = "0%";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(35, 23);
            label8.Name = "label8";
            label8.Size = new Size(125, 15);
            label8.TabIndex = 0;
            label8.Text = "OVERALL PROGRESS:";
            // 
            // panelPhase1
            // 
            panelPhase1.Controls.Add(label9);
            panelPhase1.Location = new Point(0, 347);
            panelPhase1.Name = "panelPhase1";
            panelPhase1.Size = new Size(544, 52);
            panelPhase1.TabIndex = 18;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.Location = new Point(21, 19);
            label9.Name = "label9";
            label9.Size = new Size(186, 15);
            label9.TabIndex = 0;
            label9.Text = "PHASE 1: SUBJECTS (REQUIRED)";
            // 
            // devSubjects
            // 
            devSubjects.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            devSubjects.Columns.AddRange(new DataGridViewColumn[] { colSubjectCode, colSubjectName, colInstructor, colSubmit, colStatus });
            devSubjects.Location = new Point(0, 405);
            devSubjects.Name = "devSubjects";
            devSubjects.Size = new Size(544, 230);
            devSubjects.TabIndex = 19;
            devSubjects.CellContentClick += devSubjects_CellContentClick;
            // 
            // colSubjectCode
            // 
            colSubjectCode.HeaderText = "Subject Code";
            colSubjectCode.Name = "colSubjectCode";
            // 
            // colSubjectName
            // 
            colSubjectName.HeaderText = "Subject Name";
            colSubjectName.Name = "colSubjectName";
            // 
            // colInstructor
            // 
            colInstructor.HeaderText = "Instructor";
            colInstructor.Name = "colInstructor";
            // 
            // colSubmit
            // 
            colSubmit.HeaderText = "Submit Document";
            colSubmit.Name = "colSubmit";
            colSubmit.Text = "Upload";
            colSubmit.UseColumnTextForButtonValue = true;
            // 
            // colStatus
            // 
            colStatus.HeaderText = "Status";
            colStatus.Name = "colStatus";
            // 
            // devDepartments
            // 
            devDepartments.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            devDepartments.Columns.AddRange(new DataGridViewColumn[] { colDepartment, colDeptStatus, colApprove });
            devDepartments.Location = new Point(550, 405);
            devDepartments.Name = "devDepartments";
            devDepartments.Size = new Size(528, 230);
            devDepartments.TabIndex = 20;
            devDepartments.CellContentClick += devDepartments_CellContentClick;
            // 
            // colDepartment
            // 
            colDepartment.HeaderText = "Department";
            colDepartment.Name = "colDepartment";
            // 
            // colDeptStatus
            // 
            colDeptStatus.HeaderText = "Status";
            colDeptStatus.Name = "colDeptStatus";
            // 
            // colApprove
            // 
            colApprove.HeaderText = "Action";
            colApprove.Name = "colApprove";
            colApprove.Text = "Request";
            colApprove.UseColumnTextForButtonValue = true;
            // 
            // panelPhase2
            // 
            panelPhase2.Controls.Add(label10);
            panelPhase2.Location = new Point(550, 347);
            panelPhase2.Name = "panelPhase2";
            panelPhase2.Size = new Size(528, 52);
            panelPhase2.TabIndex = 21;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label10.Location = new Point(29, 19);
            label10.Name = "label10";
            label10.Size = new Size(144, 15);
            label10.TabIndex = 1;
            label10.Text = "PHASE 2: DEPARTMENTS\r\n";
            // 
            // lblFullName
            // 
            lblFullName.AutoSize = true;
            lblFullName.Font = new Font("Verdana", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblFullName.Location = new Point(106, 198);
            lblFullName.Name = "lblFullName";
            lblFullName.Size = new Size(12, 16);
            lblFullName.TabIndex = 22;
            lblFullName.Text = " ";
            lblFullName.Click += lblFullName_Click;
            // 
            // lblStudentID
            // 
            lblStudentID.AutoSize = true;
            lblStudentID.Font = new Font("Verdana", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblStudentID.Location = new Point(106, 238);
            lblStudentID.Name = "lblStudentID";
            lblStudentID.Size = new Size(12, 16);
            lblStudentID.TabIndex = 23;
            lblStudentID.Text = " ";
            lblStudentID.Click += lblStudentID_Click;
            // 
            // lblProgram
            // 
            lblProgram.AutoSize = true;
            lblProgram.Font = new Font("Verdana", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblProgram.Location = new Point(342, 238);
            lblProgram.Name = "lblProgram";
            lblProgram.Size = new Size(12, 16);
            lblProgram.TabIndex = 24;
            lblProgram.Text = " ";
            // 
            // StudentDashboard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1078, 653);
            Controls.Add(lblProgram);
            Controls.Add(lblStudentID);
            Controls.Add(lblFullName);
            Controls.Add(panelPhase2);
            Controls.Add(devDepartments);
            Controls.Add(devSubjects);
            Controls.Add(panelPhase1);
            Controls.Add(panel2);
            Controls.Add(button1);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(panel1);
            Name = "StudentDashboard";
            Text = "StudentDashboard";
            Load += StudentDashboard_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panelPhase1.ResumeLayout(false);
            panelPhase1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)devSubjects).EndInit();
            ((System.ComponentModel.ISupportInitialize)devDepartments).EndInit();
            panelPhase2.ResumeLayout(false);
            panelPhase2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private PictureBox pictureBox1;
        private Label label4;
        private Label label1;
        private Label label3;
        private Label label2;
        private Label label5;
        private Label label6;
        private Label label7;
        private Button button1;
        private Panel panel2;
        private Label lblProgress;
        private Label label8;
        private Panel panelPhase1;
        private Label label9;
        private DataGridView devSubjects;
        private DataGridView devDepartments;
        private Panel panelPhase2;
        private Label label10;
        private DataGridViewTextBoxColumn colSubjectCode;
        private DataGridViewTextBoxColumn colSubjectName;
        private DataGridViewTextBoxColumn colInstructor;
        private DataGridViewButtonColumn colSubmit;
        private DataGridViewTextBoxColumn colStatus;
        private DataGridViewTextBoxColumn colDepartment;
        private DataGridViewTextBoxColumn colDeptStatus;
        private DataGridViewButtonColumn colApprove;
        private Label lblFullName;
        private Label lblStudentID;
        private Label lblProgram;
    }
}