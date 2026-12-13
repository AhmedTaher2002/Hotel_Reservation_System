namespace Hotel.Services.Dtos.Offer
{
    public class GetOfferResponseDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = null!;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal DiscountPercentage { get; set; }
        public bool IsActive { get; set; }
        public List<Guid> RoomsId { get; set; } = new();
        public List<int> RoomNumbers { get; set; } = new();
    }
}
