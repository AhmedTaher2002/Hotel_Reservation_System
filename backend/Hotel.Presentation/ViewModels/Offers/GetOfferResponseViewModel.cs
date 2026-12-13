namespace Hotel.Presentation.ViewModels.Offers
{
    public class GetOfferResponseViewModel
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = null!;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal DiscountPercentage { get; set; }
        public bool IsActive { get; set; }
        public IEnumerable<Guid> RoomIds { get; set; } = new List<Guid>();
        public IEnumerable<int> RoomNumbers { get; set; } = new List<int>();
    }
}
