namespace Hotel.Presentation.ViewModels.FeedBack
{
    public class GetFeedbackResponseViewModel
    {
        public Guid Id { get; set; }
        public int Rating { get; set; }
        public string Comment { get; set; } = null!;
        public DateTime? CreatedAt { get; set; }
        public string? StaffResponse { get; set; }
        public DateTime? StaffResponseAt { get; set; }
        public Guid UserId { get; set; }
        public string? GuestName { get; set; }
        public Guid RoomId { get; set; }
        public int RoomNumber { get; set; }
        public Guid ReservationId { get; set; }
    }
}
