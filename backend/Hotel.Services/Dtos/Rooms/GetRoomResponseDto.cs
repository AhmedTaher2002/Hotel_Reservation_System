namespace Hotel.Services.Dtos.Rooms
{
    public class GetRoomResponseDto
    {
        public Guid Id { get; set; }
        public int RoomNumber { get; set; }
        public decimal PricePerNight { get; set; }
        public string? Description { get; set; }
        public Guid RoomTypeId { get; set; }
        public string? RoomTypeName { get; set; }
        public IEnumerable<string> Facilities { get; set; } = [];
        public string? ImageUrl { get; set; }
    }
}
