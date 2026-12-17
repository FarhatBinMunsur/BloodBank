namespace BloodBank.BLL.DTOs
{
    public class CreateBloodRequestDto
    {
        public Guid ReceiverId { get; set; }

        public Guid DonorId { get; set; }

        public string BloodGroup { get; set; }

        public int Quantity { get; set; }

        public string HospitalName { get; set; }

        public string HospitalLocation { get; set; }

        public DateTime RequiredDate { get; set; }

        public string ContactNumber { get; set; }

        public string? AdditionalInformation { get; set; }
    }
}