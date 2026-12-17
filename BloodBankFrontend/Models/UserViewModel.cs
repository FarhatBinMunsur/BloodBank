namespace BloodBankFrontend.Models
{
    public class UserViewModel
    {
        public Guid Id { get; set; }
        public string Token { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
        public string Role { get; set; }

        public string Location {  get; set; }
        public string? BloodGroup { get; set; }

        public bool? IsAvailable {  get; set; }     //for donor

        public string PhoneNumber { get; set; }     //using in donordetails of recevier end

        public DateTime? LastDonate { get; set; } = DateTime.MinValue;
    }
}
