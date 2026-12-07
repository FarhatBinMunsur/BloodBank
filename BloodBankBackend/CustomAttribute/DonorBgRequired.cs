using BloodBankBackend.Models;
using System.ComponentModel.DataAnnotations;

namespace BloodBankBackend.CustomAttribute
{
    public class DonorBgRequired:ValidationAttribute
    {

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            var user = (User)validationContext.ObjectInstance;

            if (user.Role == "Donor" && string.IsNullOrWhiteSpace(value as string))
            {
                return new ValidationResult("BG is required for donors");
            }

            return ValidationResult.Success;

        }
    }
}
