using AutoMapper;
using BloodBankBackend.Models;
using BloodBankBackend.Models.Dto;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BloodBankBackend.Mappings
{
    public class AppMapping : Profile
    {
        public AppMapping() {
            
            CreateMap<User, LoginDto>();
            CreateMap<User, LoginResponseDto>();
            CreateMap<Notification, NotificationDto>();
            CreateMap<BloodRequest, CreateBloodRequestDto>();
            
            CreateMap<BloodRequest, ReadBloodRequestDto>()
                .ForMember(d=>d.DonorName, opt=>opt.MapFrom(src=>src.Donor.UserName))
                .ForMember(d=>d.DonorContactNumber, opt=>opt.MapFrom(src=>src.Donor.PhoneNumber));

            CreateMap<BloodRequest, ReadReceivedRequestDto>()
                .ForMember(d=>d.UserName , opt=>opt.MapFrom(src=>src.Receiver.UserName))
                .ForMember(d=>d.PhoneNumber,opt=>opt.MapFrom(src=>src.Receiver.PhoneNumber));

            CreateMap<User, GetDonorsDto>();

        }
    }
}
