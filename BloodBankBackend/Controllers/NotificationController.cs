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
            var status=requestcheck.Status;

            string msg,title;
            
            if (role == "Donor") {
                msg = $"Your blood request has been {status} by {username}";
                title = $"Request {status}";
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
                Type = $"{status}",
                IsRead = false,
                CreatedAt = DateTime.Now
            };


            context.Notifications.Add(notification);
            context.SaveChanges();

            return Ok("Success");
        }



        [HttpGet("ReadNotification")]
        public IActionResult GetNotification(Guid id) {
            
            var notification = context.Notifications.Include(u=>u.Sender).Where(u=>u.ReceiverId==id).OrderByDescending(n=>n.CreatedAt).ToList();

            if (!notification.Any()) {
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

        [HttpPatch("setRead")]
        public IActionResult setRead(Guid id)
        {
            var notification = context.Notifications.Find(id);

            if (notification == null) {
                return NotFound();
            }

            notification.IsRead = true;
            context.SaveChanges();

            return Ok("Read");
        }
    }
}
