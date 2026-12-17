
using AutoMapper;
using BloodBank.BLL.DTOs;
using BloodBank.BLL.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace BloodBankBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles ="Receiver")]
    public class ReceiverController(
        IReceiverService receiverService,
        IBloodRequestService requestService,
        IMapper mapper) : ControllerBase
    {
        [HttpGet]
        public IActionResult DashBoard()
        {
            return Ok();
        }

        [HttpGet("getdonors")]
        public async Task<IActionResult> GetDonors()
        {
            var donors = await receiverService.GetDonorsAsync();

            if (donors.Count == 0)
            {
                return NotFound("No Donors");
            }

            var result = mapper.Map<List<GetDonorsDto>>(donors);

            return Ok(result);
        }

        [HttpGet("GetDetailsOfDonor")]
        public async Task<IActionResult> GetDetailsOfDonor(Guid id)
        {
            var donor = await receiverService.GetDonorAsync(id);

            if (donor == null)
            {
                return NotFound();
            }

            var result = mapper.Map<GetDonorsDto>(donor);

            return Ok(result);
        }

        [HttpGet("MyRequest")]
        public async Task<IActionResult> GetSentRequests(Guid id)
        {
            var requests = await requestService.GetForReceiverAsync(id);

            if (requests.Count == 0)
            {
                return NotFound();
            }

            var result = mapper.Map<List<ReadBloodRequestDto>>(requests);

            return Ok(result);
        }

        [HttpGet("FilterBg")]
        public async Task<IActionResult> FilterBg(string BgValue)
        {
            var donors = await receiverService.GetDonorsAsync(BgValue);

            if (donors.Count == 0)
            {
                return NotFound("No Donors");
            }

            var result = mapper.Map<List<GetDonorsDto>>(donors);

            return Ok(result);
        }

        [HttpGet("Dashboard")]
        public async Task<IActionResult> Dashboard(Guid id)
        {
            var result = await receiverService.GetDashboardAsync(id);

            if (result == null)
                return NotFound("Receiver not found.");

            return Ok(result);
        }

        [HttpPost("CompleteRequest/{requestId:guid}")]
        public async Task<IActionResult> CompleteRequest(Guid requestId)
        {
            // Get the logged-in receiver's ID from JWT claims
            var receiverIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!Guid.TryParse(receiverIdValue, out Guid receiverId))
            {
                return Unauthorized("Invalid receiver.");
            }

            var result = await receiverService.MarkRequestCompletedAsync(
                receiverId,
                requestId
            );

            if (!result)
            {
                return BadRequest(
                    "Request cannot be completed. It may not exist, may not belong to you, or may not be accepted."
                );
            }

            return Ok("Blood donation marked as completed successfully.");
        }
    }
}
