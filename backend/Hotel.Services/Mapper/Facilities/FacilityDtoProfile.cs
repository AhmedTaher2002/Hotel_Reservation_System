using AutoMapper;
using Hotel.Domain.Entities;
using Hotel.Services.Dtos.Facility;

namespace Hotel.Services.Mapper.Facilities
{
    public class FacilityDtoProfile : Profile
    {
        public FacilityDtoProfile()
        {
            CreateMap<Facility, GetFacilityResponseDto>()
                .ForMember(dest => dest.RoomIds, opt => opt.MapFrom(src => src.RoomFacilities.Select(rf => rf.RoomId)));
            CreateMap<AddFacilityDto, Facility>()
                .ForMember(dest => dest.RoomFacilities, opt => opt.MapFrom(src => src.RoomIds.Select(roomId => new RoomFacility { RoomId = roomId })));
            CreateMap<UpdateFacilityDto, Facility>()
                .ForMember(dest => dest.RoomFacilities, opt => opt.MapFrom(src => src.RoomIds.Select(roomId => new RoomFacility { RoomId = roomId })));
        }
    }
}
