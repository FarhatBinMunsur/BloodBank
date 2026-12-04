using BloodBankBackend.EF;
using BloodBankBackend.Models;
using BloodBankBackend.Models.Dto;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BloodBankBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NotificationController (AppDbContext context): ControllerBase
    {

        [HttpPost("CreateNotification")]
        public IActionResult CreateNotification(Guid Reqid, Guid SenderId, Guid ReceiverId)
        {
            var requestcheck=context.BloodRequests.FirstOrDefault(r=>r.Id==Reqid);

            if (requestcheck == null) {
                return NotFound("No req");
            }

            var myName = context.Users.FirstOrDefault(u => u.Id == SenderId);

            var username = myName.UserName;
            var role=myName.Role;

            string msg,title;
            
            if (role == "Donor") {
                msg = $"Your blood request has been accepted by {username}";
                title = "Request Update";
            }
            else {
                msg = $"{username} sent a BloodRequest for {requestcheck.Quantity} Bag blood";
                title = "A new Request";
            }


            var notification = new Notification()
            {
                SenderId = SenderId,
                ReceiverId = ReceiverId,
                BloodRequestId = Reqid,
                Title = title,
                Message = msg,
                Type = "Accepted",
                IsRead = false,
                CreatedAt = DateTime.Now
            };


            context.Notifications.Add(notification);
            context.SaveChanges();

            return Ok("Success");
        }



        [HttpGet("ReadNotification")]
        public IActionResult GetNotification(Guid id) {
            
            var notification = context.Notifications.Include(u=>u.Sender).Where(u=>u.ReceiverId==id).ToList();

            if (notification == null) {
                return NotFound();
            }

            //List<NotificationDto> notifications;

            //foreach(var n in notification)
            //{
            //    notifications.Add(new NotificationDto
            //    {
            //        Id= n.Id,
            //        SenderId= n.SenderId,
            //        SenderName= n.SenderName,
            //        ReceiverId= n.ReceiverId,
            //        BloodRequestId= n.BloodRequestId,
            //        Title= n.Title,
            //        Message= n.Message,
            //        Type= n.Type,
            //        IsRead= n.IsRead,
            //        CreatedAt= n.CreatedAt,
            //        ReadAt= n.ReadAt,

            //    });
            //}

            return Ok(notification);
        }
    }
}
