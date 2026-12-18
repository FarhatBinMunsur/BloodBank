namespace BloodBankFrontend.Models
{

    public class DonationHistoryViewModel
    {
        public int TotalDonations { get; set; }
        public string BloodGroup { get; set; }

        public List<DonationHistoryItemViewModel> Donations { get; set; } = new();
    }

    public class DonationHistoryItemViewModel
    {
        public Guid RequestId { get; set; }

        public DateTime DonationDate { get; set; }

        public string ReceiverName { get; set; }

        public string Status { get; set; }
    }
}
