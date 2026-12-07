using AutoMapper;
using Azure.Core;
using BloodBankBackend.EF;
using BloodBankBackend.Guard;
using BloodBankBackend.Models.Dto;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace BloodBankBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    //[SessionAuthorizer]
    public class ReceiverController(AppDbContext context, IMapper mapper) : ControllerBase
    {

        [HttpGet]
        public IActionResult DashBoard()
        {
            return Ok();
        }


        public IActionResult CreateRequest() {
            return Ok();
        }

        [HttpGet("getdonors")]
        public IActionResult GetDonors()
        {
            var Donors = context.Users.Where(d=>d.Role=="Donor").ToList();

            if (Donors.Count==0)
            {
                return NotFound("No Donors");
            }

            var result = mapper.Map<List<GetDonorsDto>>(Donors);        //No mapping will show pass
            return Ok(result);
        }

        [HttpGet("GetDetailsOfDonor")]
        public IActionResult GetDetailsOfDonor(Guid id)
        {
            var donor = context.Users.FirstOrDefault(d => d.Id==id);

            if (donor == null) {
                return NotFound();
            }

            var result = mapper.Map<GetDonorsDto>(donor);

            return Ok(result);

            //return Ok(donor);

        }

        [HttpGet("MyRequest")]
        public IActionResult GetSentRequests(Guid id)
        {
            //var result=context.BloodRequests.Where(r=>r.ReceiverId==id).ToList();

            var result = context.BloodRequests.Include(r => r.Donor).Where(r => r.ReceiverId == id).ToList();

            if (result.Count==0) { 
                return NotFound();
            }

            var myRequests=mapper.Map<List<ReadBloodRequestDto>>(result);

            //foreach (var r in result) {
            //    myRequests.Add(
            //            new ReadBloodRequestDto
            //            {
            //                RequestId=r.Id,
            //                DonorName=r.Donor.UserName,
            //                BloodGroup=r.BloodGroup,
            //                Quantity=r.Quantity,
            //                HospitalName=r.HospitalName,
            //                HospitalLocation=r.HospitalLocation,
            //                RequiredDate=r.RequiredDate,
            //                DonorContactNumber=r.Donor.PhoneNumber,
            //                AdditionalInformation=r.AdditionalInformation,
            //                Status=r.Status

            //            }
            //    );
            //}


            return Ok(myRequests);
        }

        [HttpGet("FilterBg")]
        public IActionResult FilterBg(string BgValue)
        {
            var Donors = context.Users.Where(d => d.BloodGroup == BgValue).ToList();

            if (Donors.Count == 0)
            {
                return NotFound("No Donors");
            }

            var result = mapper.Map<List<GetDonorsDto>>(Donors);

            return Ok(result);

            //return Ok(Donors);
        }




    }
}
