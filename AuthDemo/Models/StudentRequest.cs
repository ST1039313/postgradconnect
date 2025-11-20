namespace AuthDemo.Models
{
     public class StudentRequest
    {
        public int Id { get; set; }
        public string StudentName { get; set; }
        public string RequestDetails { get; set; }

        // Optional fields for assignment
        public string AssignedConsultant { get; set; } = "Unassigned";
        public string Status { get; set; } = "Pending";
    }
}
