using System.ComponentModel.DataAnnotations;

namespace BloodBankFrontend.Models
{
    public class RegisterViewModel
    {
        public Guid Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string UserName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [MinLength(5)]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [Required]
        [Compare("Password")]
        public string ConfirmPassword { get; set; } = string.Empty;

        [Required]
        [StringLength(11, MinimumLength = 11)]
        [RegularExpression(@"^01[3-9]\d{8}$",
            ErrorMessage = "Enter a valid Bangladeshi phone number.")]
        public string PhoneNumber { get; set; } = string.Empty;

        [Required]
        public string Role { get; set; } = string.Empty;

        
        public string? BloodGroup { get; set; }

        public DateTime? LastDonate { get; set; }

        [Required]
        public string Location { get; set; }

        public bool IsAvailable { get; set; } = false;
    }
}

