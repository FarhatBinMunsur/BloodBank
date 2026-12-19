using System.ComponentModel.DataAnnotations;
using BloodBank.DAL.CustomAttribute;
namespace BloodBank.DAL.Models
{
    public class User
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        [MaxLength(100)]
        public string UserName { get; set; }

        [Required]
        public string Email { get; set; }

        [Required]
        [MinLength(5)]
        public string Password { get; set; }

        [Required]
        [Length(11,11)]
        public string PhoneNumber { get; set; }

        [Required]
        public string Role { get; set; }

        [DonorBgRequired(ErrorMessage ="Select Bg")]
        public string? BloodGroup { get; set; }

        public DateTime? LastDonate{ get; set; }

        [Required]
        public string Location {  get; set; }

        public bool IsAvailable{ get; set; }=false;

        public Profile? Profile { get; set; }
    }
}
