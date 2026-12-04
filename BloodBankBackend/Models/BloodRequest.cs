using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BloodBankBackend.Models
{
    public class BloodRequest
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        // Receiver who sends the request
        [Required]
        public Guid ReceiverId { get; set; }

        // Donor who receives the request
        [Required]
        public Guid DonorId { get; set; }

        [Required]
        [Range(1,3)]
        public string BloodGroup { get; set; }

        [Required]
        public int Quantity { get; set; } = 1;

        [Required]
        public string HospitalName { get; set; }

        [Required]
        public string HospitalLocation { get; set; }

        [Required]
        public DateTime RequiredDate { get; set; }

        [Required]
        public string ContactNumber { get; set; }

        public string? AdditionalInformation { get; set; }

        public string Status { get; set; } = "Pending";

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Navigation properties
        [ForeignKey("ReceiverId")]
        public User Receiver { get; set; }

        [ForeignKey("DonorId")]
        public User Donor { get; set; }
    }
}
