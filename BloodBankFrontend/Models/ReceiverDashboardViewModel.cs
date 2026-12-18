namespace BloodBankFrontend.Models;

public class ReceiverDashboardViewModel
{
    public Guid Id { get; set; }
    public string UserName { get; set; }
    public string Email { get; set; }
    public string PhoneNumber { get; set; }

    public int TotalRequests { get; set; }
    public int PendingRequests { get; set; }
    public int AcceptedRequests { get; set; }
    public int CancelledRequests { get; set; }
    public string? ProfileImage { get; set; }

    public List<ReceiverRecentRequestViewModel> RecentRequests { get; set; }
        = new();
}

public class ReceiverRecentRequestViewModel
{
    public Guid Id { get; set; }
    public string BloodGroup { get; set; }
    public string Status { get; set; }
    public DateTime? CreatedAt { get; set; }

}