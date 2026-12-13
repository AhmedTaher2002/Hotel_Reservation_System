namespace Hotel.Services.Dtos.Facility
{
    public class GetFacilityResponseDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public string? IconURL { get; set; }
        public List<Guid> RoomIds { get; set; } = new List<Guid>();
    }
}
