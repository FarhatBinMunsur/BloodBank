using System.Text.Json.Serialization;

namespace BloodBankFrontend.Models
{
    public class ReadBloodRequestViewModel
    {
        [JsonPropertyName("id")]
        public Guid RequestId { get; set; }

        public string DonorName { get; set; }

        public string BloodGroup { get; set; }

        public int Quantity { get; set; }

        public string HospitalName { get; set; }

        public string HospitalLocation { get; set; }

        public DateTime RequiredDate { get; set; }

        public string DonorContactNumber { get; set; }

        public string? AdditionalInformation { get; set; }

        public string Status { get; set; }
    }
}
