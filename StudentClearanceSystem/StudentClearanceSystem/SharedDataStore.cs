using System.Collections.Generic;

namespace StudentClearanceSystem
{
    public static class SharedDataStore
    {
        public static List<SubjectRequest> SubjectRequests = new List<SubjectRequest>
        {
            new SubjectRequest { ReqID = "REQ-001", SubjectCode = "IT101", Subject = "Programming 1", InstructorName = "Mr. Cruz",  Status = "Pending" },
            new SubjectRequest { ReqID = "REQ-002", SubjectCode = "IT102", Subject = "Database",       InstructorName = "Ms. Reyes", Status = "Pending" },
        };

        public static List<DepartmentRequest> DepartmentRequests = new List<DepartmentRequest>
        {
            new DepartmentRequest { Department = "Library",         Status = "Locked" },
            new DepartmentRequest { Department = "Accounting",      Status = "Locked" },
            new DepartmentRequest { Department = "Guidance Office", Status = "Locked" },
            new DepartmentRequest { Department = "Registrar",       Status = "Locked" },
        };

        public static void SetStudentInfo(string id, string name, string prog)
        {
            foreach (var r in SubjectRequests) { r.StudentID = id; r.StudentName = name; r.Program = prog; }
            foreach (var d in DepartmentRequests) { d.StudentID = id; d.StudentName = name; d.Program = prog; }
        }

        public static bool AllSubjectsApproved()
        {
            if (SubjectRequests.Count == 0) return false;
            foreach (var r in SubjectRequests) if (r.Status != "Approved") return false;
            return true;
        }

        public static bool AllDepartmentsApproved()
        {
            if (DepartmentRequests.Count == 0) return false;
            foreach (var d in DepartmentRequests) if (d.Status != "Approved") return false;
            return true;
        }
    }

    public class SubjectRequest
    {
        public string ReqID          { get; set; }
        public string StudentID      { get; set; } = "";
        public string StudentName    { get; set; } = "";
        public string Program        { get; set; } = "";
        public string SubjectCode    { get; set; }
        public string Subject        { get; set; }
        public string InstructorName { get; set; }
        public string FilePath       { get; set; } = "";
        public string Status         { get; set; } = "Pending";
        public string DateSubmitted  { get; set; } = "";
        public string RejectReason   { get; set; } = "";
    }

    public class DepartmentRequest
    {
        public string StudentID     { get; set; } = "";
        public string StudentName   { get; set; } = "";
        public string Program       { get; set; } = "";
        public string Department    { get; set; }
        public string Status        { get; set; } = "Locked";
        public string DateRequested { get; set; } = "";
        public string RejectReason  { get; set; } = "";
    }
}
