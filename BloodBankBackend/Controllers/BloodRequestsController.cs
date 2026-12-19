using BloodBank.BLL.DTOs;
using BloodBank.BLL.Services;
using Microsoft.AspNetCore.Mvc;

namespace BloodBankBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BloodRequestsController(IBloodRequestService service) : ControllerBase
    {
        [HttpGet("getAllRequest")]
        public async Task<IActionResult> GetAllRequest()
        {
            var requests = await service.GetAllAsync();

            if (requests.Count == 0)
            {
                return NotFound("No Blood Requests Found");
            }

            return Ok(requests);
        }

        [HttpPost("CreateRequest")]
        public async Task<IActionResult> CreateRequest([FromBody] CreateBloodRequestDto request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var id = await service.CreateAsync(request);

            if (id == null)
            {
                return NotFound("Receiver or donor not found.");
            }

            if (id == Guid.Empty)
            {
                return BadRequest("Invalid request information.");
            }

            return Ok(id);
        }

        [HttpGet("CancelRequest")]
        public async Task<IActionResult> CancelRequest(Guid id)
        {
            
            var req = await service.GetAllAsync();
            var treq=req.FirstOrDefault(r=>r.Id==id);
            
            if (treq.Status != "Pending")
            {
                return BadRequest("Not pending req.");
            }

            var result = await service.ChangeStatusAsync(id, "Cancelled");
            if (!result)
            {
                return BadRequest("Error");
            }

            return Ok(treq);
        }
    }
}
