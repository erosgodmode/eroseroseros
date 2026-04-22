namespace StudentClearanceSystem
{
    partial class InstructorDashboard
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(InstructorDashboard));
            panel1 = new Panel();
            pictureBox1 = new PictureBox();
            label4 = new Label();
            label1 = new Label();
            label3 = new Label();
            label2 = new Label();
            devInstructor = new DataGridView();
            RequestID = new DataGridViewTextBoxColumn();
            StudentID = new DataGridViewTextBoxColumn();
            FullName = new DataGridViewTextBoxColumn();
            Program = new DataGridViewTextBoxColumn();
            Subject = new DataGridViewTextBoxColumn();
            Phase = new DataGridViewTextBoxColumn();
            Status = new DataGridViewTextBoxColumn();
            DateRequested = new DataGridViewTextBoxColumn();
            Approve = new DataGridViewButtonColumn();
            Reject = new DataGridViewButtonColumn();
            button1 = new Button();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)devInstructor).BeginInit();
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
            panel1.Size = new Size(1041, 175);
            panel1.TabIndex = 2;
            panel1.Paint += panel1_Paint;
            // pictureBox1
            pictureBox1.BackColor = Color.Transparent;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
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
            // devInstructor
            devInstructor.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            devInstructor.Columns.AddRange(new DataGridViewColumn[] { RequestID, StudentID, FullName, Program, Subject, Phase, Status, DateRequested, Approve, Reject });
            devInstructor.Location = new Point(0, 171);
            devInstructor.Name = "devInstructor";
            devInstructor.Size = new Size(1041, 233);
            devInstructor.TabIndex = 3;
            devInstructor.CellContentClick += devInstructor_CellContentClick;
            // RequestID
            RequestID.HeaderText = "Request ID";
            RequestID.Name = "RequestID";
            // StudentID
            StudentID.HeaderText = "Student ID";
            StudentID.Name = "StudentID";
            // FullName
            FullName.HeaderText = "Full Name";
            FullName.Name = "FullName";
            // Program
            Program.HeaderText = "Program";
            Program.Name = "Program";
            // Subject
            Subject.HeaderText = "Subject";
            Subject.Name = "Subject";
            // Phase
            Phase.HeaderText = "Phase";
            Phase.Name = "Phase";
            // Status
            Status.HeaderText = "Status";
            Status.Name = "Status";
            // DateRequested
            DateRequested.HeaderText = "Date Requested";
            DateRequested.Name = "DateRequested";
            // Approve
            Approve.HeaderText = "Approve";
            Approve.Name = "Approve";
            Approve.Text = "Approve";
            Approve.UseColumnTextForButtonValue = true;
            // Reject
            Reject.HeaderText = "Reject";
            Reject.Name = "Reject";
            Reject.Text = "Reject";
            Reject.UseColumnTextForButtonValue = true;
            // button1
            button1.Location = new Point(471, 415);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 4;
            button1.Text = "Logout";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // InstructorDashboard
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1041, 450);
            Controls.Add(button1);
            Controls.Add(devInstructor);
            Controls.Add(panel1);
            Name = "InstructorDashboard";
            Text = "InstructorDashboard";
            Load += InstructorDashboard_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)devInstructor).EndInit();
            ResumeLayout(false);
        }

        private Panel panel1;
        private PictureBox pictureBox1;
        private Label label4;
        private Label label1;
        private Label label3;
        private Label label2;
        private DataGridView devInstructor;
        private Button button1;
        private DataGridViewTextBoxColumn RequestID;
        private DataGridViewTextBoxColumn StudentID;
        private DataGridViewTextBoxColumn FullName;
        private DataGridViewTextBoxColumn Program;
        private DataGridViewTextBoxColumn Subject;
        private DataGridViewTextBoxColumn Phase;
        private DataGridViewTextBoxColumn Status;
        private DataGridViewTextBoxColumn DateRequested;
        private DataGridViewButtonColumn Approve;
        private DataGridViewButtonColumn Reject;
    }
}