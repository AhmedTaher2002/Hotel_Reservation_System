using Hotel.Domin.Entities.Enums;

namespace Hotel.Services.Dtos.Reservation
{
    public class GetReservationsResponseDto
    {
        public Guid Id { get; set; }
        public DateOnly CheckInDate { get; set; }
        public DateOnly CheckOutDate { get; set; }
        public List<Guid> RoomIds { get; set; } = new();
        public List<int> RoomNumbers { get; set; } = new();
        public ReservationStatus Status { get; set; }
        public decimal TotalPrice { get; set; }
        public Guid UserId { get; set; }
        public string? GuestName { get; set; }
    }
}
