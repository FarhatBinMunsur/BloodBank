using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.BLL.DTOs
{
    public class AdminDashboardDTO
    {
        // Admin Details
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;

        // User Statistics
        public int TotalDonors { get; set; }
        public int TotalAdmins { get; set; }
        public int TotalReceivers { get; set; }

        // Blood Request Statistics
        public int TotalRequests { get; set; }
        public int AcceptedRequests { get; set; }
        public int PendingRequests { get; set; }
        public int CompletedRequests { get; set; }


        public string? ProfileImage { get; set; }
    }
}
