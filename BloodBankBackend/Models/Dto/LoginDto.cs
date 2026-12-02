using System.ComponentModel.DataAnnotations;

namespace BloodBankBackend.Models.Dto
{
    public class LoginDto
    {
        public string Email { get; set; }
  
        public string Password { get; set; }

        
    }
}
