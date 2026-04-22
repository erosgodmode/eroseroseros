using System;
using System.Drawing;
using System.Windows.Forms;

namespace StudentClearanceSystem
{
    public partial class AdminDashboard : Form
    {
        string adminName;
        string adminID;

        public AdminDashboard() { InitializeComponent(); }

        public AdminDashboard(string fullname, string id)
        {
            InitializeComponent();
            this.adminName = fullname;
            this.adminID = id;
        }

        private void AdminDashboard_Load(object sender, EventArgs e)
        {
            RefreshGrid();
        }

        private void RefreshGrid()
        {
            devAdmin.Rows.Clear();

            foreach (var dept in SharedDataStore.DepartmentRequests)
            {
                int i = devAdmin.Rows.Add(
                    dept.StudentID,
                    dept.StudentName,
                    dept.Program,
                    dept.Department,
                    dept.Status,
                    dept.DateRequested
                );
                SetStatusColor(devAdmin.Rows[i].Cells["colAdminStatus"], dept.Status);
            }
        }

        private void devAdmin_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            string col = devAdmin.Columns[e.ColumnIndex].Name;
            var dept = SharedDataStore.DepartmentRequests[e.RowIndex];

            if (dept.Status != "Requested")
            {
                MessageBox.Show(
                    dept.Status == "Locked" || dept.Status == "Pending"
                        ? "Student has not sent a request for this department yet."
                        : "This request has already been processed.",
                    "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (col == "colAdminApprove")
            {
                if (MessageBox.Show(
                    "Approve " + dept.StudentName + "'s request for " + dept.Department + "?",
                    "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                    == DialogResult.Yes)
                {
                    dept.Status = "Approved";
                    RefreshGrid();
                    MessageBox.Show(dept.StudentName + "'s " + dept.Department + " clearance is APPROVED.",
                        "Approved", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    if (SharedDataStore.AllDepartmentsApproved())
                        MessageBox.Show(dept.StudentName + " is now FULLY CLEARED!",
                            "Student Cleared", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else if (col == "colAdminReject")
            {
                string reason = Microsoft.VisualBasic.Interaction.InputBox(
                    "Enter reason for rejection (optional):",
                    "Reject Request", "");

                dept.Status = "Rejected";
                dept.RejectReason = reason;

                RefreshGrid();
                MessageBox.Show(dept.StudentName + "'s request for " + dept.Department + " is REJECTED.",
                    "Rejected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void SetStatusColor(DataGridViewCell cell, string status)
        {
            switch (status)
            {
                case "Approved":
                    cell.Style.BackColor = Color.FromArgb(198, 239, 206);
                    cell.Style.ForeColor = Color.FromArgb(0, 97, 0);
                    break;
                case "Requested":
                    cell.Style.BackColor = Color.FromArgb(255, 235, 156);
                    cell.Style.ForeColor = Color.FromArgb(156, 87, 0);
                    break;
                case "Rejected":
                    cell.Style.BackColor = Color.FromArgb(255, 199, 206);
                    cell.Style.ForeColor = Color.FromArgb(156, 0, 6);
                    break;
                case "Locked":
                    cell.Style.BackColor = Color.FromArgb(220, 220, 220);
                    cell.Style.ForeColor = Color.Gray;
                    break;
                default:
                    cell.Style.BackColor = Color.White;
                    cell.Style.ForeColor = Color.Black;
                    break;
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e) { }

        private void button1_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to logout?", "Logout",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                new LoginForm().Show();
                this.Hide();
            }
        }
    }
}