namespace BloodBankBackend.Models.Dto
{
    public class GetDonorsDto
    {
        public Guid Id { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string BloodGroup { get; set; }
        public string Location { get; set; }
        public DateTime? LastDonate { get; set; }
        public bool IsAvailable { get; set; }
    }
}
