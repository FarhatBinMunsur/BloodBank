namespace BloodBankFrontend.Models
{
    public class AdminDashboardViewModel
    {
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;

        public int TotalDonors { get; set; }
        public int TotalAdmins { get; set; }
        public int TotalReceivers { get; set; }

        public int TotalRequests { get; set; }
        public int AcceptedRequests { get; set; }
        public int PendingRequests { get; set; }

        public int CompletedRequests { get; set; }

        public string? ProfileImage { get; set; }
    }
}
