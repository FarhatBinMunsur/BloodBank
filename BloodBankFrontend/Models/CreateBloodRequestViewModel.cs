using System.ComponentModel.DataAnnotations;

public class CreateBloodRequestViewModel
{
    [Required]
    public Guid DonorId { get; set; }

    [Required]
    public string BloodGroup { get; set; }

    [Required]
    [Range(1, 3)]
    public int Quantity { get; set; } = 1;

    [Required]
    public string HospitalName { get; set; }

    [Required]
    public string HospitalLocation { get; set; }

    [Required]
    public DateTime RequiredDate { get; set; }=DateTime.Now;

    [Required]
    public string ContactNumber { get; set; }

    public string? AdditionalInformation { get; set; }
}