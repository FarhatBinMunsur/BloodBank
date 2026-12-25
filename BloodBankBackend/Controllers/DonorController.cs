using AutoMapper;
using BloodBank.BLL.DTOs;
using BloodBank.BLL.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BloodBankBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles ="Donor")]
    public class DonorController(
        IDonorService donorService,
        IBloodRequestService requestService,
        IMapper mapper) : ControllerBase
    {
        [HttpGet("ReceivedRequsts")]
        public async Task<IActionResult> ReceivedRequsts(Guid id)
        {
            var requests = await donorService.GetReceivedRequestsAsync(id);

            //if (requests.Count == 0)
            //{
            //    return NotFound();
            //}

            var result = mapper.Map<List<ReadReceivedRequestDto>>(requests);

            return Ok(result);
        }

        [HttpPut("AcceptRequest")]
        //[HttpPut("AcceptRequest/{id}")]

        public async Task<IActionResult> AcceptRequest(Guid id)
        {
            var requests = await requestService.GetAllAsync();

            var request = requests.FirstOrDefault(r => r.Id == id);

            if (request == null)
            {
                return NotFound("Request not found.");
            }

            if (request.Status == "Rejected" || request.Status == "Cancelled" || request.Status=="Completed")
            {
                return BadRequest($"Cannot accept this request because it is already {request.Status}.");
            }

            if (request.Status == "Accepted")
            {
                return BadRequest("This request is already accepted.");
            }

            var result = await requestService.ChangeStatusAsync(id, "Accepted");

            if (!result)
            {
                return NotFound("Failed to update request.");
            }

            return Ok("Request Accepted Successfully.");
        }

        [HttpPut("RejectRequest")]
        public async Task<IActionResult> RejectRequest(Guid id)
        {

            var requests = await requestService.GetAllAsync();

            var request = requests.FirstOrDefault(r => r.Id == id);

            if (request == null)
            {
                return NotFound("Request not found.");
            }

            if (request.Status != "Pending")
            {
                return BadRequest("Not a Pending req.Cant Reject.");
            }

            var result = await requestService.ChangeStatusAsync(id, "Rejected");

            if (!result)
            {
                return NotFound("No dataa");
            }

            return Ok("Rejected");
        }

        [HttpPut("SetIsReady")]
        public async Task<IActionResult> SetIsReady(Guid id, bool isReady)
        {
            var result = await donorService.SetAvailabilityAsync(id, isReady);

            if (!result)
            {
                return NotFound("Last Donation time is less than 3 month.");
            }

            return Ok();
        }

        [HttpGet("Dashboard")]
        //[AllowAnonymous]
        public async Task<IActionResult> Dashboard(Guid id)
        {
            var result = await donorService.GetDashboardAsync(id);

            if (result == null)
                return NotFound("Donor not found.");

            return Ok(result);
        }

        [HttpGet("DonationHistory")]
        public async Task<IActionResult> DonationHistory(Guid id)
        {
            var result = await donorService.GetDonationHistoryAsync(id);

            return Ok(result);
        }
    }
}
