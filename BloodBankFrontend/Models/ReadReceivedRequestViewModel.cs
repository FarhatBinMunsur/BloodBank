namespace BloodBankFrontend.Models
{
    public class ReadReceivedRequestViewModel
    {
        public Guid RequestId { get; set; }

        public string ReceiverName { get; set; }

        public Guid ReceiverId { get; set; }

        public Guid DonorId { get; set; }

        //public string BloodGroup { get; set; }

        public int Quantity { get; set; }

        public string HospitalName { get; set; }

        public string HospitalLocation { get; set; }

        public DateTime RequiredDate { get; set; }

        public string ReceiverContactNumber { get; set; }

        public string Status { get; set; }

        public string? AdditionalInformation { get; set; }
    }
}
