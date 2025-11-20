namespace AuthDemo.Models
{
    public class AdminDashboardViewModel
    {
        public List<StudentRequest> StudentRequests { get; set; } = new();
        public List<Consultant> Consultants { get; set; } = new();
       
    }
}
