using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.BLL.DTOs
{
    public class ReceiverDashboardDTO
    {
        // Receiver information
        public Guid Id { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }

        // Request statistics
        public int TotalRequests { get; set; }
        public int PendingRequests { get; set; }
        public int AcceptedRequests { get; set; }
        public int CancelledRequests { get; set; }

        public string? ProfileImage { get; set; }
        // Recent request information
        public List<ReceiverRecentRequestDTO> RecentRequests { get; set; } = new();
    }

    public class ReceiverRecentRequestDTO
    {
        public Guid Id { get; set; }
        public string BloodGroup { get; set; }
        public string Status { get; set; }
        public DateTime? CreatedAt { get; set; }
    }
}
