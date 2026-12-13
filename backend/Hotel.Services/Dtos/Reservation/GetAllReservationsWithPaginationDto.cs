using Hotel.Domin.Entities.Enums;

namespace Hotel.Services.Dtos.Reservation
{
    public class GetAllReservationsWithPaginationDto
    {
        public DateOnly? CheckInDate { get; set; }
        public ReservationStatus? Status { get; set; }

        /// <summary>Set by the API for a guest, so a guest can only ever read their own stays.</summary>
        public Guid? UserId { get; set; }

        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}
