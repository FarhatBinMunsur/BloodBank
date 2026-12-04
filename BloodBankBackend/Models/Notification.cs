using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BloodBankBackend.Models
{
    public class Notification
    {

        
            [Key]
            public Guid Id { get; set; } = Guid.NewGuid();

            [Required]
            public Guid SenderId { get; set; }

            [Required]
            public Guid ReceiverId { get; set; }

            [Required]
            public Guid BloodRequestId { get; set; }

            [Required]
            public string Title { get; set; }       //Notification title

            [Required]
            public string Message { get; set; }

            [Required]
            public string Type { get; set; }        //newRequest, Accepted, Rejected

            public bool IsRead { get; set; } = false;

            public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

            public DateTime? ReadAt { get; set; }


            // Navigation properties

            [ForeignKey("SenderId")]
            public User? Sender { get; set; }

            [ForeignKey("ReceiverId")]
            public User? Receiver { get; set; }

            [ForeignKey("BloodRequestId")]
            public BloodRequest? BloodRequest { get; set; }

            public string SenderName
            {
                get { return Sender.UserName; }
            }
        }
}

