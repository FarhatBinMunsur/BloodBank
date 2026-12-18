using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.BLL.DTOs
{
    public class DonationHistoryDTO
    {
        public int TotalDonations { get; set; }
        public string BloodGroup { get; set; }

        public List<DonationHistoryItemDTO> Donations { get; set; } = new();
    }

    public class DonationHistoryItemDTO
    {
        public Guid RequestId { get; set; }

        public DateTime DonationDate { get; set; }

        public string ReceiverName { get; set; }

        public string Status { get; set; }
    }
}
