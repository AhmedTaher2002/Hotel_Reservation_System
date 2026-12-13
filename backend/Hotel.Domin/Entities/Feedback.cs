using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel.Domain.Entities
{
    public class Feedback : BaseEntity
    {
        public int Rating { get; set; }  
        public string Comment { get; set; } = null!;

        public string? StaffResponse { get; set; }
        public DateTime? StaffResponseAt { get; set; }

        public Guid UserId { get; set; }
        public AppUser User { get; set; } = null!;

        public Guid RoomId { get; set; }
        public Room Room { get; set; } = null!;

        public Guid ReservationId { get; set; }
        public Reservation Reservation { get; set; } = null!;
    }
}
