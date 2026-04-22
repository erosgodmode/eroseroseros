using System;
using System.IO;
using System.Windows.Forms;

namespace StudentClearanceSystem
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (username == "" || password == "")
            {
                MessageBox.Show("Enter username and password.");
                return;
            }

            string path = Path.Combine(Application.StartupPath, "accounts.txt");

            if (!File.Exists(path))
            {
                MessageBox.Show(
                    "accounts.txt not found!\n\nPlace file here:\n" +
                    Application.StartupPath);
                return;
            }

            bool loginSuccess = false;

            string[] lines = File.ReadAllLines(path);

            foreach (string rawLine in lines)
            {
                string line = rawLine.Trim().TrimEnd('\r').TrimEnd('\n');

                if (string.IsNullOrWhiteSpace(line)) continue;
                if (line.ToLower().StartsWith("username")) continue;

                string[] data = line.Split(',');
                if (data.Length < 5) continue;

                string fileUser = data[0].Trim().TrimEnd('\r');
                string filePass = data[1].Trim().TrimEnd('\r');
                string role = data[2].Trim().TrimEnd('\r');
                string fullname = data[3].Trim().TrimEnd('\r');
                string studentID = data[4].Trim().TrimEnd('\r');
                string program = data.Length > 5 ? data[5].Trim().TrimEnd('\r') : "N/A";

                if (string.Equals(username, fileUser, StringComparison.OrdinalIgnoreCase)
                    && string.Equals(password, filePass, StringComparison.Ordinal))
                {
                    loginSuccess = true;

                    // ── STUDENT ──────────────────────────────────────────
                    if (role.Equals("Student", StringComparison.OrdinalIgnoreCase))
                    {
                        // Reset shared data for new student session
                        SharedDataStore.SetStudentInfo(studentID, fullname, program);

                        StudentDashboard dash = new StudentDashboard(fullname, studentID, program);
                        dash.Show();
                        this.Hide();
                    }

                    // ── INSTRUCTOR ───────────────────────────────────────
                    else if (role.Equals("Instructor", StringComparison.OrdinalIgnoreCase))
                    {
                        InstructorDashboard instrDash = new InstructorDashboard(fullname, studentID);
                        instrDash.Show();
                        this.Hide();
                    }

                    // ── ADMIN ────────────────────────────────────────────
                    else if (role.Equals("Admin", StringComparison.OrdinalIgnoreCase))
                    {
                        AdminDashboard adminDash = new AdminDashboard(fullname, studentID);
                        adminDash.Show();
                        this.Hide();
                    }

                    break;
                }
            }

            if (!loginSuccess)
            {
                MessageBox.Show("Invalid login. Please check your username and password.");
            }
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            RegistrationForm reg = new RegistrationForm(this);
            reg.Show();
            this.Hide();
        }

        private void pictureBox1_Click(object sender, EventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }
        private void label2_Click(object sender, EventArgs e) { }
        private void label5_Click(object sender, EventArgs e) { }
        private void label9_Click(object sender, EventArgs e) { }
        private void LoginForm_Load(object sender, EventArgs e) { }
    }
}
