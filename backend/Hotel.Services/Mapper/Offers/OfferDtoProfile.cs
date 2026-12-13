using AutoMapper;
using Hotel.Domain.Entities;
using Hotel.Services.Dtos.Offer;

namespace Hotel.Services.Mapper.Offers
{
    public class OfferDtoProfile : Profile
    {
        public OfferDtoProfile()
        {
            CreateMap<Offer, GetOfferResponseDto>()
                .ForMember(dest => dest.RoomsId, opt => opt.MapFrom(src => src.OfferRooms.Select(r => r.RoomId)))
                .ForMember(dest => dest.RoomNumbers, opt => opt.MapFrom(src => src.OfferRooms.Select(r => r.Room.RoomNumber)));
            CreateMap<AddOfferDto, Offer>();
        }
    }
}
