namespace BloodBankBackend.Models.Dto
{
    public class ReadReceivedRequestDto
    {
        public Guid Id { get; set; }

        public string UserName { get; set; }        //ReceiverName **automapping korar jnno ,We used UserName here

        public Guid ReceiverId { get; set; }

        public Guid DonorId {  get; set; }

        //public string BloodGroup { get; set; }

        public int Quantity { get; set; }

        public string HospitalName { get; set; }

        public string HospitalLocation { get; set; }

        public DateTime RequiredDate { get; set; }

        public string PhoneNumber { get; set; }

        public string Status { get; set; }

        public string? AdditionalInformation { get; set; }
    }
}
