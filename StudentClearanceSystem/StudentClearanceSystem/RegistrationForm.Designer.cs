namespace StudentClearanceSystem
{
    partial class RegistrationForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(RegistrationForm));
            panel1 = new Panel();
            pictureBox1 = new PictureBox();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            label10 = new Label();
            panel2 = new Panel();
            label12 = new Label();
            grpUserRole = new GroupBox();
            rdoAdmin = new RadioButton();
            rdoInstructor = new RadioButton();
            rdoStudent = new RadioButton();
            txtIdnumber = new TextBox();
            txtFullname = new TextBox();
            txtUsername = new TextBox();
            txtPassword = new TextBox();
            textBox1 = new TextBox();
            button1 = new Button();
            button2 = new Button();
            label11 = new Label();
            label13 = new Label();
            comboBox1 = new ComboBox();
            comboBox2 = new ComboBox();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel2.SuspendLayout();
            grpUserRole.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.MenuHighlight;
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(384, 118);
            panel1.TabIndex = 0;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.Transparent;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(12, -7);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(88, 82);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 6;
            pictureBox1.TabStop = false;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.ForeColor = Color.White;
            label4.Location = new Point(14, 95);
            label4.Name = "label4";
            label4.Size = new Size(137, 15);
            label4.TabIndex = 5;
            label4.Text = "Fill in all fields to register";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.White;
            label3.Location = new Point(12, 68);
            label3.Name = "label3";
            label3.Size = new Size(192, 25);
            label3.TabIndex = 4;
            label3.Text = "Create your account";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = Color.White;
            label2.Location = new Point(106, 43);
            label2.Name = "label2";
            label2.Size = new Size(206, 15);
            label2.TabIndex = 3;
            label2.Text = "A.C. Cortes Ave., Mandaue City, Cebu";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(106, 9);
            label1.Name = "label1";
            label1.Size = new Size(231, 34);
            label1.TabIndex = 7;
            label1.Text = "University of Cebu - Lapu-Lapu and \r\nMandaue";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Verdana", 6.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(22, 147);
            label5.Name = "label5";
            label5.Size = new Size(139, 12);
            label5.TabIndex = 3;
            label5.Text = "REGISTRATION DETAILS";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Verdana", 6.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(22, 189);
            label6.Name = "label6";
            label6.Size = new Size(67, 12);
            label6.TabIndex = 4;
            label6.Text = "ID NUMBER";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Verdana", 6.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.Location = new Point(23, 248);
            label7.Name = "label7";
            label7.Size = new Size(66, 12);
            label7.TabIndex = 5;
            label7.Text = "FULL NAME";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Verdana", 6.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label8.Location = new Point(25, 305);
            label8.Name = "label8";
            label8.Size = new Size(66, 12);
            label8.TabIndex = 6;
            label8.Text = "USERNAME";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Verdana", 6.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label9.Location = new Point(197, 305);
            label9.Name = "label9";
            label9.Size = new Size(67, 12);
            label9.TabIndex = 7;
            label9.Text = "PASSWORD";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Verdana", 6.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label10.Location = new Point(25, 362);
            label10.Name = "label10";
            label10.Size = new Size(122, 12);
            label10.TabIndex = 8;
            label10.Text = "CONFIRM PASSWORD";
            // 
            // panel2
            // 
            panel2.BackColor = SystemColors.MenuHighlight;
            panel2.Controls.Add(label12);
            panel2.Dock = DockStyle.Bottom;
            panel2.Location = new Point(0, 542);
            panel2.Name = "panel2";
            panel2.Size = new Size(384, 36);
            panel2.TabIndex = 10;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Verdana", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label12.ForeColor = Color.White;
            label12.Location = new Point(25, 11);
            label12.Name = "label12";
            label12.Size = new Size(204, 13);
            label12.TabIndex = 11;
            label12.Text = "UCLM · Student Clearance System";
            // 
            // grpUserRole
            // 
            grpUserRole.Controls.Add(rdoAdmin);
            grpUserRole.Controls.Add(rdoInstructor);
            grpUserRole.Controls.Add(rdoStudent);
            grpUserRole.Font = new Font("Verdana", 6.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            grpUserRole.Location = new Point(14, 421);
            grpUserRole.Name = "grpUserRole";
            grpUserRole.Size = new Size(236, 59);
            grpUserRole.TabIndex = 11;
            grpUserRole.TabStop = false;
            grpUserRole.Text = "USER ROLE";
            // 
            // rdoAdmin
            // 
            rdoAdmin.Appearance = Appearance.Button;
            rdoAdmin.Font = new Font("Verdana", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rdoAdmin.Location = new Point(164, 17);
            rdoAdmin.Name = "rdoAdmin";
            rdoAdmin.Size = new Size(67, 32);
            rdoAdmin.TabIndex = 2;
            rdoAdmin.TabStop = true;
            rdoAdmin.Text = " Admin";
            rdoAdmin.UseVisualStyleBackColor = true;
            rdoAdmin.CheckedChanged += rdoAdmin_CheckedChanged;
            // 
            // rdoInstructor
            // 
            rdoInstructor.Appearance = Appearance.Button;
            rdoInstructor.Font = new Font("Verdana", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rdoInstructor.Location = new Point(79, 17);
            rdoInstructor.Name = "rdoInstructor";
            rdoInstructor.Size = new Size(79, 32);
            rdoInstructor.TabIndex = 1;
            rdoInstructor.TabStop = true;
            rdoInstructor.Text = " Instructor";
            rdoInstructor.UseVisualStyleBackColor = true;
            rdoInstructor.CheckedChanged += rdoInstructor_CheckedChanged;
            // 
            // rdoStudent
            // 
            rdoStudent.Appearance = Appearance.Button;
            rdoStudent.Font = new Font("Verdana", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rdoStudent.Location = new Point(6, 17);
            rdoStudent.Name = "rdoStudent";
            rdoStudent.Size = new Size(67, 32);
            rdoStudent.TabIndex = 0;
            rdoStudent.TabStop = true;
            rdoStudent.Text = " Student";
            rdoStudent.UseVisualStyleBackColor = true;
            rdoStudent.CheckedChanged += rdoStudent_CheckedChanged;
            // 
            // txtIdnumber
            // 
            txtIdnumber.BorderStyle = BorderStyle.FixedSingle;
            txtIdnumber.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtIdnumber.Location = new Point(25, 204);
            txtIdnumber.Name = "txtIdnumber";
            txtIdnumber.Size = new Size(166, 29);
            txtIdnumber.TabIndex = 12;
            // 
            // txtFullname
            // 
            txtFullname.BorderStyle = BorderStyle.FixedSingle;
            txtFullname.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtFullname.Location = new Point(25, 263);
            txtFullname.Name = "txtFullname";
            txtFullname.Size = new Size(166, 29);
            txtFullname.TabIndex = 13;
            // 
            // txtUsername
            // 
            txtUsername.BorderStyle = BorderStyle.FixedSingle;
            txtUsername.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtUsername.Location = new Point(25, 320);
            txtUsername.Name = "txtUsername";
            txtUsername.PlaceholderText = " Username";
            txtUsername.Size = new Size(166, 29);
            txtUsername.TabIndex = 14;
            // 
            // txtPassword
            // 
            txtPassword.BorderStyle = BorderStyle.FixedSingle;
            txtPassword.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPassword.Location = new Point(197, 320);
            txtPassword.Name = "txtPassword";
            txtPassword.PlaceholderText = "  ********";
            txtPassword.Size = new Size(158, 29);
            txtPassword.TabIndex = 15;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // textBox1
            // 
            textBox1.BorderStyle = BorderStyle.FixedSingle;
            textBox1.Font = new Font("Verdana", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBox1.Location = new Point(25, 377);
            textBox1.Name = "textBox1";
            textBox1.PlaceholderText = " Repeat password";
            textBox1.Size = new Size(330, 27);
            textBox1.TabIndex = 16;
            textBox1.UseSystemPasswordChar = true;
            // 
            // button1
            // 
            button1.BackColor = Color.White;
            button1.FlatAppearance.BorderColor = SystemColors.MenuHighlight;
            button1.FlatAppearance.MouseDownBackColor = Color.Transparent;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Verdana", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button1.Location = new Point(25, 486);
            button1.Name = "button1";
            button1.Size = new Size(126, 39);
            button1.TabIndex = 17;
            button1.Text = "Back to login";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.Gold;
            button2.FlatAppearance.BorderColor = Color.Gold;
            button2.FlatAppearance.MouseDownBackColor = Color.Transparent;
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("Verdana", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button2.ForeColor = Color.Black;
            button2.Location = new Point(213, 486);
            button2.Name = "button2";
            button2.Size = new Size(126, 39);
            button2.TabIndex = 18;
            button2.Text = "Register";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Verdana", 6.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label11.Location = new Point(197, 189);
            label11.Name = "label11";
            label11.Size = new Size(60, 12);
            label11.TabIndex = 19;
            label11.Text = "PROGRAM";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Verdana", 6.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label13.Location = new Point(198, 248);
            label13.Name = "label13";
            label13.Size = new Size(71, 12);
            label13.TabIndex = 20;
            label13.Text = "YEAR LEVEL";
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "BSIT", "BSCS" });
            comboBox1.Location = new Point(198, 208);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(157, 23);
            comboBox1.TabIndex = 21;
            // 
            // comboBox2
            // 
            comboBox2.FormattingEnabled = true;
            comboBox2.Items.AddRange(new object[] { "1st Year", "2nd Year", "3rd Year", "4th Year" });
            comboBox2.Location = new Point(198, 267);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new Size(157, 23);
            comboBox2.TabIndex = 22;
            // 
            // RegistrationForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(384, 578);
            Controls.Add(comboBox2);
            Controls.Add(comboBox1);
            Controls.Add(label13);
            Controls.Add(label11);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(textBox1);
            Controls.Add(txtPassword);
            Controls.Add(txtUsername);
            Controls.Add(txtFullname);
            Controls.Add(txtIdnumber);
            Controls.Add(grpUserRole);
            Controls.Add(panel2);
            Controls.Add(label10);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(panel1);
            Name = "RegistrationForm";
            Text = "RegistrationForm";
            Load += RegistrationForm_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            grpUserRole.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private PictureBox pictureBox1;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label label9;
        private Label label10;
        private Panel panel2;
        private Label label12;
        private GroupBox grpUserRole;
        private RadioButton rdoStudent;
        private RadioButton rdoAdmin;
        private RadioButton rdoInstructor;
        private TextBox txtIdnumber;
        private TextBox txtFullname;
        private TextBox txtUsername;
        private TextBox txtPassword;
        private TextBox textBox1;
        private Button button1;
        private Button button2;
        private Label label11;
        private Label label13;
        private ComboBox comboBox1;
        private ComboBox comboBox2;
    }
}