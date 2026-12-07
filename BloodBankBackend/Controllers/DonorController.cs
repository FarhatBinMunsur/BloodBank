using AutoMapper;
using BloodBankBackend.EF;
using BloodBankBackend.Models.Dto;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics.Contracts;

namespace BloodBankBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DonorController(AppDbContext context,IMapper mapper) : ControllerBase
    {

        [HttpGet("ReceivedRequsts")]
        public IActionResult ReceivedRequsts( Guid id)
        {
            var requests = context.BloodRequests.Include(d=>d.Receiver).Where(d=>d.DonorId==id).ToList();

           
            if (requests == null)
            {
                return NotFound();
            }

            var reqlist= mapper.Map<List<ReadReceivedRequestDto>>(requests);

            //foreach (var request in requests) {
            //    reqlist.Add(new ReadReceivedRequestDto
            //    {
            //        RequestId = request.Id,
            //        ReceiverId=request.ReceiverId,
            //        DonorId=request.DonorId,
            //        ReceiverName=request.Receiver.UserName,
            //        //BloodGroup=request.BloodGroup,
            //        Quantity=request.Quantity,
            //        HospitalName=request.HospitalName,
            //        HospitalLocation=request.HospitalLocation,
            //        RequiredDate=request.RequiredDate,
            //        ReceiverContactNumber=request.Receiver.PhoneNumber,
            //        AdditionalInformation=request.AdditionalInformation,
            //        Status=request.Status,
            //    });
            //}

            return Ok(reqlist);
        }

        [HttpPut("AcceptRequest")]
        public IActionResult AcceptRequest(Guid id)
        {
            var result = context.BloodRequests.Find(id);

            if (result == null || result.Status== "Accepted") {
                return NotFound("No dataa");
            }
            result.Status = "Accepted";

            context.SaveChanges();

            return Ok("Accepted");
        }

        [HttpPut("RejectRequest")]
        public IActionResult RejectRequest(Guid id)
        {
            var result = context.BloodRequests.Find(id);

            if (result == null)
            {
                return NotFound("No dataa");
            }

            result.Status = "Rejected";

            context.SaveChanges();

            return Ok("Accepted");
        }

        [HttpPut("SetIsReady")]
        public IActionResult SetIsReady(Guid id,bool isReady)
        {
            var result=context.Users.Find(id);

            if (result == null) {
                return NotFound();
            }

            result.IsAvailable= isReady;

            context.SaveChanges();

            return Ok();
        }
    }
}
