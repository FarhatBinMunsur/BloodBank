using System.ComponentModel.DataAnnotations;

namespace BloodBankFrontend.Models
{
    public class ProfileViewModel
    {
        public Guid Id { get; set; }

        [Required]
        [StringLength(100)]
        public string UserName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        [Required]
        [RegularExpression(@"^\d{11}$",
            ErrorMessage = "Phone number must contain 11 digits.")]
        public string PhoneNumber { get; set; } = string.Empty;

        public string Role { get; set; } = string.Empty;

        public string? BloodGroup { get; set; }

        [Required]
        public string Location { get; set; } = string.Empty;

        public string? ProfileImage { get; set; }

        public IFormFile? Image { get; set; }
    }
}
