using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.BLL.DTOs
{
    public class DonorDashboardDTO
    {
        public Guid Id { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
        public string BloodGroup { get; set; }

        public int TotalRequests { get; set; }
        public int AcceptedRequests { get; set; }
        public int CompletedRequests { get; set; }
        public int PendingRequests { get; set; }
        public int RejectedRequests { get; set; }

        public bool IsReady { get; set; }

        public DateTime? LastDonatedDate { get; set; }
        public DateTime? NextAvailableDate { get; set; }
        public bool CanDonate { get; set; }
        public string? ProfileImage { get; set; }

    }
}
