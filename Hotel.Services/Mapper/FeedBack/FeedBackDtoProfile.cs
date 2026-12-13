using AutoMapper;
using Hotel.Domain.Entities;
using Hotel.Services.Dtos.FeedBack;

namespace Hotel.Services.Mapper.FeedBack
{
    public class FeedBackDtoProfile : Profile
    {
        public FeedBackDtoProfile()
        {
            CreateMap<AddFeedBackDto, Feedback>();
            CreateMap<Feedback, GetFeedbackResponseDto>()
                .ForMember(dest => dest.GuestName, opt => opt.MapFrom(src => src.User.FirstName + " " + src.User.LastName))
                .ForMember(dest => dest.RoomNumber, opt => opt.MapFrom(src => src.Room.RoomNumber));
        }
    }
}
