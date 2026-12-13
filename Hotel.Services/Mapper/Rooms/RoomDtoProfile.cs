using AutoMapper;
using Hotel.Domain.Entities;
using Hotel.Services.Dtos.Rooms;

namespace Hotel.Services.Mapper.Rooms
{
    public class RoomDtoProfile : Profile
    {
        public RoomDtoProfile()
        {
            CreateMap<Room, GetRoomResponseDto>()
                .ForMember(dest => dest.RoomTypeName, opt => opt.MapFrom(src => src.RoomType.Name))
                .ForMember(dest => dest.Facilities, opt => opt.MapFrom(src => src.Facilities.Select(f => f.Facility.Name)))
                .ForMember(dest => dest.ImageUrl, opt => opt.MapFrom(src => src.Images.Select(i => i.ImageUrl).FirstOrDefault()));
            CreateMap<AddRoomDto, Room>();
            CreateMap<UpdateRoomDto, Room>();
        }
    }
}
