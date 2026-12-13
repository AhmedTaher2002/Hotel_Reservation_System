using AutoMapper;
using Hotel.Domain.Entities;
using Hotel.Services.Dtos.Reservation;

namespace Hotel.Services.Mapper.Reservations
{
    public class ReservationDtoProfile : Profile
    {
        public ReservationDtoProfile()
        {
            CreateMap<Reservation, GetByIdReservationDTO>()
                .ForMember(dest => dest.RoomIds, opt => opt.MapFrom(src => src.ReservationRooms.Select(r => r.RoomId)))
                .ForMember(dest => dest.RoomNumbers, opt => opt.MapFrom(src => src.ReservationRooms.Select(r => r.Room.RoomNumber)))
                .ForMember(dest => dest.GuestName, opt => opt.MapFrom(src => src.User.FirstName + " " + src.User.LastName));

            CreateMap<Reservation, GetReservationsResponseDto>()
                .ForMember(dest => dest.RoomIds, opt => opt.MapFrom(src => src.ReservationRooms.Select(r => r.RoomId)))
                .ForMember(dest => dest.RoomNumbers, opt => opt.MapFrom(src => src.ReservationRooms.Select(r => r.Room.RoomNumber)))
                .ForMember(dest => dest.GuestName, opt => opt.MapFrom(src => src.User.FirstName + " " + src.User.LastName));

            CreateMap<AddReservationDto, Reservation>()
                .ForMember(dest => dest.ReservationRooms,
                    opt => opt.MapFrom(src => src.RoomIds.Select(roomId => new ReservationRoom { RoomId = roomId, NumberOfNights = src.StayDays }).ToList()));
        }
    }
}
