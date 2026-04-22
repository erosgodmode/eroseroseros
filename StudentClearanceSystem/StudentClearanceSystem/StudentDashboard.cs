using System;
using System.Drawing;
using System.Windows.Forms;

namespace StudentClearanceSystem
{
    public partial class StudentDashboard : Form
    {
        string fullname;
        string studentID;
        string program;

        public StudentDashboard() { InitializeComponent(); }

        public StudentDashboard(string fullname, string studentID, string program)
        {
            InitializeComponent();
            this.fullname = fullname;
            this.studentID = studentID;
            this.program = program;
        }

        // ══════════════════════════════════════════════
        // LOAD
        // ══════════════════════════════════════════════
        private void StudentDashboard_Load(object sender, EventArgs e)
        {
            lblFullName.Text = fullname;
            lblStudentID.Text = studentID;
            lblProgram.Text = program;

            SharedDataStore.SetStudentInfo(studentID, fullname, program);

            RefreshSubjects();
            RefreshDepartments();
            UpdateProgress();
        }

        // ══════════════════════════════════════════════
        // REFRESH PHASE 1
        // ══════════════════════════════════════════════
        private void RefreshSubjects()
        {
            devSubjects.Rows.Clear();

            foreach (var req in SharedDataStore.SubjectRequests)
            {
                int i = devSubjects.Rows.Add(
                    req.SubjectCode,
                    req.Subject,
                    req.InstructorName,
                    "Upload",
                    req.Status
                );
                SetStatusColor(devSubjects.Rows[i].Cells["colStatus"], req.Status);
            }
        }

        // ══════════════════════════════════════════════
        // REFRESH PHASE 2
        // ══════════════════════════════════════════════
        private void RefreshDepartments()
        {
            devDepartments.Rows.Clear();

            bool unlocked = SharedDataStore.AllSubjectsApproved();
            devDepartments.Enabled = unlocked;
            panelPhase2.Enabled = unlocked;

            foreach (var dept in SharedDataStore.DepartmentRequests)
            {
                if (unlocked && dept.Status == "Locked")
                    dept.Status = "Pending";

                int i = devDepartments.Rows.Add(
                    dept.Department,
                    dept.Status,
                    dept.Status == "Pending" ? "Request" : "—"
                );
                SetStatusColor(devDepartments.Rows[i].Cells["colDeptStatus"], dept.Status);
            }
        }

        // ══════════════════════════════════════════════
        // PHASE 1 — UPLOAD CLICK
        // colSubmit is the button column
        // ══════════════════════════════════════════════
        private void devSubjects_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (devSubjects.Columns[e.ColumnIndex].Name != "colSubmit") return;

            var req = SharedDataStore.SubjectRequests[e.RowIndex];

            if (req.Status == "Approved")
            {
                MessageBox.Show("This subject is already approved.", "Info",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (OpenFileDialog dlg = new OpenFileDialog())
            {
                dlg.Title = "Upload document for " + req.Subject;
                dlg.Filter = "Files|*.pdf;*.jpg;*.jpeg;*.png;*.docx|All Files|*.*";

                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    req.FilePath = dlg.FileName;
                    req.Status = "Submitted";
                    req.DateSubmitted = DateTime.Now.ToString("MM/dd/yyyy hh:mm tt");

                    RefreshSubjects();
                    UpdateProgress();

                    MessageBox.Show("Document submitted for " + req.Subject +
                        ".\nWaiting for instructor approval.", "Submitted",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        // ══════════════════════════════════════════════
        // PHASE 2 — REQUEST CLICK
        // colApprove is the button column (named "Action" in header)
        // ══════════════════════════════════════════════
        private void devDepartments_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (devDepartments.Columns[e.ColumnIndex].Name != "colApprove") return;

            var dept = SharedDataStore.DepartmentRequests[e.RowIndex];

            if (dept.Status != "Pending")
            {
                MessageBox.Show("This request has already been sent or processed.", "Info",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            dept.Status = "Requested";
            dept.DateRequested = DateTime.Now.ToString("MM/dd/yyyy hh:mm tt");

            RefreshDepartments();

            if (SharedDataStore.AllDepartmentsApproved())
                MessageBox.Show("Clearance Completed!\nYou are officially CLEARED.",
                    "SUCCESS", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // ══════════════════════════════════════════════
        // UPDATE PROGRESS %
        // ══════════════════════════════════════════════
        private void UpdateProgress()
        {
            int total = SharedDataStore.SubjectRequests.Count;
            int done = 0;

            foreach (var r in SharedDataStore.SubjectRequests)
                if (r.Status == "Approved") done++;

            int pct = total > 0 ? (done * 100) / total : 0;
            lblProgress.Text = pct + "%";
            lblProgress.ForeColor = pct == 100 ? Color.Green : Color.OrangeRed;

            if (pct == 100 && !devDepartments.Enabled)
            {
                devDepartments.Enabled = true;
                panelPhase2.Enabled = true;

                foreach (var d in SharedDataStore.DepartmentRequests)
                    if (d.Status == "Locked") d.Status = "Pending";

                RefreshDepartments();
                MessageBox.Show("Phase 2 Unlocked! You may now request department clearances.",
                    "Phase 2 Unlocked", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // ══════════════════════════════════════════════
        // REFRESH BUTTON — click to check instructor/admin actions
        // Add a Button named btnRefresh to your form and wire this
        // ══════════════════════════════════════════════
        public void btnRefresh_Click(object sender, EventArgs e)
        {
            // Check for rejections and notify student
            foreach (var req in SharedDataStore.SubjectRequests)
            {
                if (req.Status == "Rejected")
                {
                    string reason = string.IsNullOrEmpty(req.RejectReason) ? "No reason given." : req.RejectReason;
                    MessageBox.Show("Your document for " + req.Subject + " was REJECTED.\n" +
                        "Reason: " + reason + "\n\nPlease re-upload.",
                        "Rejected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    req.Status = "Pending";
                    req.FilePath = "";
                }
            }

            foreach (var dept in SharedDataStore.DepartmentRequests)
            {
                if (dept.Status == "Rejected")
                {
                    string reason = string.IsNullOrEmpty(dept.RejectReason) ? "No reason given." : dept.RejectReason;
                    MessageBox.Show("Your request for " + dept.Department + " was REJECTED.\n" +
                        "Reason: " + reason + "\n\nPlease re-request.",
                        "Rejected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    dept.Status = "Pending";
                }
            }

            RefreshSubjects();
            RefreshDepartments();
            UpdateProgress();

            if (SharedDataStore.AllDepartmentsApproved())
                MessageBox.Show("Clearance Completed!\nYou are officially CLEARED.",
                    "SUCCESS", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // ══════════════════════════════════════════════
        // STATUS CELL COLORS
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

        private void lblFullName_Click(object sender, EventArgs e) { }
        private void lblStudentID_Click(object sender, EventArgs e) { }
    }
}
