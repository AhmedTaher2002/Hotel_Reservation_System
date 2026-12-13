namespace Hotel.Presentation.ViewModels.Reservation
{
    public class GetReservationViewModel
    {
        public Guid Id { get; set; }
        public DateOnly CheckInDate { get; set; }
        public DateOnly CheckOutDate { get; set; }
        public string Status { get; set; } = null!;
        public decimal TotalPrice { get; set; }
        public List<Guid> RoomIds { get; set; } = new();
        public List<int> RoomNumbers { get; set; } = new();
        public Guid UserId { get; set; }
        public string? GuestName { get; set; }
    }
}
