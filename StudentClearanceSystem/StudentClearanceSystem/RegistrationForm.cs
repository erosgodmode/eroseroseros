using System;
using System.IO;
using System.Windows.Forms;

namespace StudentClearanceSystem
{
    public partial class RegistrationForm : Form
    {
        private LoginForm loginForm;

        public RegistrationForm(LoginForm login)
        {
            InitializeComponent();
            loginForm = login;
        }

        private void RegistrationForm_Load(object sender, EventArgs e)
        {
            comboBox1.Enabled = false;
            comboBox2.Enabled = false;
        }

        private void rdoStudent_CheckedChanged(object sender, EventArgs e)
        {
            comboBox1.Enabled = rdoStudent.Checked;
            comboBox2.Enabled = rdoStudent.Checked;
        }

        private void rdoInstructor_CheckedChanged(object sender, EventArgs e)
        {
            comboBox1.Enabled = false;
            comboBox2.Enabled = false;
            comboBox1.SelectedIndex = -1;
            comboBox2.SelectedIndex = -1;
        }

        private void rdoAdmin_CheckedChanged(object sender, EventArgs e)
        {
            comboBox1.Enabled = false;
            comboBox2.Enabled = false;
            comboBox1.SelectedIndex = -1;
            comboBox2.SelectedIndex = -1;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            loginForm.Show();
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string id = txtIdnumber.Text.Trim();
            string fullname = txtFullname.Text.Trim();
            string program = comboBox1.Text.Trim();
            string year = comboBox2.Text.Trim();
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();
            string confirmPassword = textBox1.Text.Trim();

            string role = "";

            if (rdoStudent.Checked)
                role = "Student";
            else if (rdoInstructor.Checked)
                role = "Instructor";
            else if (rdoAdmin.Checked)
                role = "Admin";
            else
            {
                MessageBox.Show("Please select a user role.");
                return;
            }

            if (id == "" || fullname == "" || username == "" || password == "")
            {
                MessageBox.Show("Please complete all fields.");
                return;
            }

            if (role == "Student" && (program == "" || year == ""))
            {
                MessageBox.Show("Students must select Program and Year Level.");
                return;
            }

            if (password != confirmPassword)
            {
                MessageBox.Show("Passwords do not match!");
                return;
            }

            try
            {
                string path = Path.Combine(Application.StartupPath, "accounts.txt");

                if (!File.Exists(path))
                {
                    File.WriteAllText(path,
                        "username,password,role,fullname,studentID,program" +
                        Environment.NewLine);
                }

                string[] accounts = File.ReadAllLines(path);
                foreach (string account in accounts)
                {
                    string[] data = account.Split(',');
                    if (data.Length < 1) continue;
                    if (data[0].Trim().ToLower() == username.ToLower())
                    {
                        MessageBox.Show("Username already exists!");
                        return;
                    }
                }

                string newAccount = string.Join(",",
                    username, password, role, fullname, id,
                    string.IsNullOrEmpty(program) ? "N/A" : program);

                File.AppendAllText(path, newAccount + Environment.NewLine);

                MessageBox.Show("Account successfully created! You can now login.");

                loginForm.Show();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("ERROR: " + ex.Message);
            }
        }
    }
}