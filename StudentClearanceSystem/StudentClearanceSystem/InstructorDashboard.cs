using System;
using System.Drawing;
using System.Windows.Forms;

namespace StudentClearanceSystem
{
    public partial class InstructorDashboard : Form
    {
        string instructorName;
        string instructorID;

        public InstructorDashboard() { InitializeComponent(); }

        public InstructorDashboard(string fullname, string id)
        {
            InitializeComponent();
            this.instructorName = fullname;
            this.instructorID = id;
        }

        // ══════════════════════════════════════════════
        // LOAD
        // ══════════════════════════════════════════════
        private void InstructorDashboard_Load(object sender, EventArgs e)
        {
            RefreshGrid();
        }

        // ══════════════════════════════════════════════
        // REFRESH — reads from SharedDataStore
        // Column names from Designer:
        //   RequestID, StudentID, FullName, Program,
        //   Subject, Phase, Status, DateRequested,
        //   Approve, Reject
        // ══════════════════════════════════════════════
        private void RefreshGrid()
        {
            devInstructor.Rows.Clear();

            foreach (var req in SharedDataStore.SubjectRequests)
            {
                int i = devInstructor.Rows.Add(
                    req.ReqID,
                    req.StudentID,
                    req.StudentName,
                    req.Program,
                    req.Subject,
                    "Phase 1",
                    req.Status,
                    req.DateSubmitted
                );

                SetStatusColor(devInstructor.Rows[i].Cells["Status"], req.Status);
            }
        }

        // ══════════════════════════════════════════════
        // APPROVE / REJECT
        // ══════════════════════════════════════════════
        private void devInstructor_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            string col = devInstructor.Columns[e.ColumnIndex].Name;
            var req = SharedDataStore.SubjectRequests[e.RowIndex];

            // Only act on Submitted requests
            if (req.Status != "Submitted")
            {
                MessageBox.Show("This request has no uploaded document yet or has already been processed.",
                    "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (col == "Approve")
            {
                if (MessageBox.Show(
                    "Approve document for " + req.StudentName + " — " + req.Subject + "?",
                    "Confirm Approval", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                    == DialogResult.Yes)
                {
                    req.Status = "Approved";
                    RefreshGrid();
                    MessageBox.Show(req.StudentName + "'s document for " + req.Subject + " is APPROVED.",
                        "Approved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else if (col == "Reject")
            {
                string reason = Microsoft.VisualBasic.Interaction.InputBox(
                    "Enter reason for rejection (optional):",
                    "Reject Document", "");

                req.Status = "Rejected";
                req.RejectReason = reason;
                req.FilePath = "";

                RefreshGrid();
                MessageBox.Show(req.StudentName + "'s document for " + req.Subject + " is REJECTED.",
                    "Rejected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // ══════════════════════════════════════════════
        // DOUBLE CLICK ROW — open uploaded file
        // ══════════════════════════════════════════════
        private void devInstructor_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var req = SharedDataStore.SubjectRequests[e.RowIndex];

            if (!string.IsNullOrEmpty(req.FilePath) && System.IO.File.Exists(req.FilePath))
                System.Diagnostics.Process.Start(req.FilePath);
            else
                MessageBox.Show("No file uploaded for this request.", "No File",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // ══════════════════════════════════════════════
        // STATUS COLORS
        // ══════════════════════════════════════════════
        private void SetStatusColor(DataGridViewCell cell, string status)
        {
            switch (status)
            {
                case "Approved":
                    cell.Style.BackColor = Color.FromArgb(198, 239, 206);
                    cell.Style.ForeColor = Color.FromArgb(0, 97, 0);
                    break;
                case "Submitted":
                    cell.Style.BackColor = Color.FromArgb(255, 235, 156);
                    cell.Style.ForeColor = Color.FromArgb(156, 87, 0);
                    break;
                case "Rejected":
                    cell.Style.BackColor = Color.FromArgb(255, 199, 206);
                    cell.Style.ForeColor = Color.FromArgb(156, 0, 6);
                    break;
                default:
                    cell.Style.BackColor = Color.White;
                    cell.Style.ForeColor = Color.Black;
                    break;
            }
        }

        // ══════════════════════════════════════════════
        // LOGOUT
        // ══════════════════════════════════════════════
        private void button1_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to logout?", "Logout",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                new LoginForm().Show();
                this.Hide();
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e) { }
    }
}
