using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.BLL.DTOs
{
    public class ProfileUpdateDTO
    {
        public string UserName { get; set; } = string.Empty;

        public string PhoneNumber { get; set; } = string.Empty;

        public string Location { get; set; } = string.Empty;

        public string? ProfileImage { get; set; }
    }
}
