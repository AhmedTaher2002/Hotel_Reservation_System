namespace Hotel.Presentation.ViewModels.Reservation
{
    public class GetReservationsResponseViewModel
    {
        public Guid Id { get; set; }
        public DateOnly CheckInDate { get; set; }
        public DateOnly CheckOutDate { get; set; }
        public List<int> RoomNumbers { get; set; } = new();
        public string Status { get; set; } = null!;
        public decimal TotalPrice { get; set; }
        public string? GuestName { get; set; }
    }
}
