using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.DAL.Models
{
    public class Profile
    {
        public Guid Id { get; set; }

        public Guid UserId { get; set; }

        public string? ProfileImage { get; set; }

        public User User { get; set; } = null!;
    }
}
