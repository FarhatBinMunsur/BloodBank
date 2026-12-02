using System.ComponentModel.DataAnnotations;

namespace BloodBankBackend.Models
{
    public class User
    {
        [Key]
        public Guid Id { get; set; }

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

        public string? BloodGroup { get; set; }

        public DateTime? LastDonate{ get; set; }
        
        public string? Location {  get; set; }

        public bool IsAvailable{ get; set; }=false;
    }
}
