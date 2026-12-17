
using AutoMapper;
using BloodBank.BLL.DTOs;
using BloodBank.BLL.Services;
using Microsoft.AspNetCore.Mvc;

namespace BloodBankBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NotificationController(
        INotificationService service,
        IMapper mapper) : ControllerBase
    {
        [HttpPost("CreateNotification")]
        public async Task<IActionResult> CreateNotification(
            Guid Reqid,
            Guid SenderId,
            Guid ReceiverId)
        {
            var result = await service.CreateAsync(
                Reqid,
                SenderId,
                ReceiverId
            );

            if (!result)
            {
                return NotFound("Request, sender or receiver not found.");
            }

            return Ok("Success");
        }

        [HttpGet("ReadNotification")]
        public async Task<IActionResult> GetNotification(Guid id)
        {
            var notifications = await service.GetForReceiverAsync(id);

            if (notifications.Count == 0)
            {
                return NotFound();
            }

            var result = mapper.Map<List<NotificationDto>>(notifications);

            return Ok(result);
        }

        [HttpPatch("setRead")]
        public async Task<IActionResult> SetRead(Guid id)
        {
            var result = await service.MarkReadAsync(id);

            if (!result)
            {
                return NotFound();
            }

            return Ok("Read");
        }

        [HttpGet("UnreadCount")]
        public async Task<IActionResult> UnreadCount(Guid id)
        {
            var count = await service.GetUnreadCountAsync(id);

            return Ok(count);
        }
    }
}
