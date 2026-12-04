using Microsoft.AspNetCore.Mvc;
using BloodBankBackend.EF;
using BloodBankBackend.Models;
using BloodBankBackend.Models.Dto;

namespace BloodBankBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BloodRequestsController(AppDbContext context)
        : ControllerBase
    {

        [HttpGet("getAllRequest")]
        public IActionResult getAllRequest()
        {
            var reqs=context.BloodRequests.ToList();
            if (reqs == null)
            {
                return NotFound();
            }
            return Ok(reqs);
        }

       
        [HttpPost("CreateRequest")]
        public IActionResult CreateRequest(CreateBloodRequestDto request)
        {
            // Find Receiver
            var receiver = context.Users.FirstOrDefault(
                u => u.Id == request.ReceiverId &&
                     u.Role == "Receiver");

            if (receiver == null)
            {
                return NotFound("Receiver not found.");
            }

            // Find Donor
            var donor = context.Users.FirstOrDefault(
                u => u.Id == request.DonorId &&
                     u.Role == "Donor");

            if (donor == null)
            {
                return NotFound("Donor not found.");
            }

            // Validate date
            if (request.RequiredDate.Date < DateTime.UtcNow.Date)
            {
                return BadRequest("Required date cannot be in the past.");
            }

            // Create BloodRequest object
            var bloodRequest = new BloodRequest
            {
                ReceiverId = request.ReceiverId,
                DonorId = request.DonorId,
                BloodGroup = request.BloodGroup,
                Quantity = request.Quantity,
                HospitalName = request.HospitalName,
                HospitalLocation = request.HospitalLocation,
                RequiredDate = request.RequiredDate,
                ContactNumber = request.ContactNumber,
                AdditionalInformation = request.AdditionalInformation,
                Status = "Pending",
                CreatedAt = DateTime.UtcNow
            };

            // Save into database
            context.BloodRequests.Add(bloodRequest);

            context.SaveChanges();

            //return Ok(new
            //{
            //    message = "Blood request sent successfully.",
            //    requestId = bloodRequest.Id
            //});

            return Ok(bloodRequest.Id);
        }

        [HttpGet("CancelRequest")]
        public IActionResult CancelRequest(Guid id)
        {
            var result = context.BloodRequests.FirstOrDefault(r=>r.Id==id);

            if(result == null || result.Status== "Cancelled")
            {
                return NotFound();
            }

            result.Status = "Cancelled";

            context.SaveChanges();

            return Ok();
        }
    }
}
