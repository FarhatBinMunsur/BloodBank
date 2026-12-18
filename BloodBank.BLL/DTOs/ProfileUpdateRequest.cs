using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace BloodBank.BLL.DTOs
{
    public class ProfileUpdateRequest
    {
        [Required]
        [StringLength(100)]
        public string UserName { get; set; } = string.Empty;

        [Required]
        [RegularExpression(@"^\d{11}$")]
        public string PhoneNumber { get; set; } = string.Empty;

        [Required]
        public string Location { get; set; } = string.Empty;

        public IFormFile? Image { get; set; }
    }
}
