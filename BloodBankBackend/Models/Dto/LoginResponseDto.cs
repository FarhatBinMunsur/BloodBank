namespace BloodBankBackend.Models.Dto
{
    public class LoginResponseDto
    {
        public Guid Id { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
        public string Role { get; set; }
        public string? BloodGroup { get; set; }
    }
}
