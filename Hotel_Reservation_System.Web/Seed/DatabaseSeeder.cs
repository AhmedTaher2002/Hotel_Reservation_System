using Hotel.Domain.Entities;
using Hotel.Domin.Entities.Enums;
using Hotel.Persistence.Data.Contexts;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Hotel_Reservation_System.Web.Seed
{
    /// <summary>
    /// The two things a fresh installation needs: the roles the authorization policies name, and, in
    /// Development only, a small set of demo accounts and rooms so every screen has something to show.
    /// Production gets the roles and nothing else: no demo user and no default password ever ships there.
    /// </summary>
    public static class DatabaseSeeder
    {
        public const string AdminRole = "Admin";
        public const string StaffRole = "Staff";
        public const string GuestRole = "Guest";

        public static async Task SeedRolesAsync(IServiceProvider services)
        {
            var roleManager = services.GetRequiredService<RoleManager<IdentityRole<Guid>>>();

            foreach (var role in new[] { AdminRole, StaffRole, GuestRole })
            {
                if (await roleManager.RoleExistsAsync(role)) continue;
                await roleManager.CreateAsync(new IdentityRole<Guid>(role));
            }
        }

        public static async Task SeedDemoDataAsync(IServiceProvider services)
        {
            var users = services.GetRequiredService<UserManager<AppUser>>();
            var db = services.GetRequiredService<AppDbContext>();

            var admin = await EnsureUserAsync(users, "admin", "admin@hotel.local", "System", "Administrator", AdminRole);
            var staff = await EnsureUserAsync(users, "staff", "staff@hotel.local", "Front", "Desk", StaffRole);
            var guest = await EnsureUserAsync(users, "guest", "guest@hotel.local", "Omar", "Hassan", GuestRole);

            if (await db.RoomTypes.AnyAsync()) return;

            var standard = new RoomType { Name = "Standard", MaxGuests = 2 };
            var deluxe = new RoomType { Name = "Deluxe", MaxGuests = 3 };
            var suite = new RoomType { Name = "Suite", MaxGuests = 4 };
            db.RoomTypes.AddRange(standard, deluxe, suite);

            var wifi = new Facility { Name = "Wi-Fi" };
            var airConditioning = new Facility { Name = "Air conditioning" };
            var tv = new Facility { Name = "Smart TV" };
            var miniBar = new Facility { Name = "Mini bar" };
            var seaView = new Facility { Name = "Sea view" };
            var balcony = new Facility { Name = "Balcony" };
            db.Facilities.AddRange(wifi, airConditioning, tv, miniBar, seaView, balcony);

            var rooms = new List<Room>
            {
                new() { RoomNumber = 101, RoomType = standard, PricePerNight = 90m, Description = "Double room facing the garden." },
                new() { RoomNumber = 102, RoomType = standard, PricePerNight = 95m, Description = "Double room with a work desk." },
                new() { RoomNumber = 201, RoomType = deluxe, PricePerNight = 150m, Description = "Deluxe room with a sea view balcony." },
                new() { RoomNumber = 202, RoomType = deluxe, PricePerNight = 155m, Description = "Deluxe corner room, quiet side." },
                new() { RoomNumber = 301, RoomType = suite, PricePerNight = 240m, Description = "Suite with a separate living room." },
                new() { RoomNumber = 302, RoomType = suite, PricePerNight = 260m, Description = "Suite on the top floor with a terrace." }
            };
            db.Rooms.AddRange(rooms);

            db.RoomImages.AddRange(
                new RoomImage { Room = rooms[2], ImageUrl = "/img/room-201.svg" },
                new RoomImage { Room = rooms[4], ImageUrl = "/img/room-301.svg" });

            db.Set<RoomFacility>().AddRange(
                new RoomFacility { Room = rooms[0], Facility = wifi },
                new RoomFacility { Room = rooms[0], Facility = tv },
                new RoomFacility { Room = rooms[2], Facility = wifi },
                new RoomFacility { Room = rooms[2], Facility = seaView },
                new RoomFacility { Room = rooms[2], Facility = balcony },
                new RoomFacility { Room = rooms[4], Facility = wifi },
                new RoomFacility { Room = rooms[4], Facility = miniBar },
                new RoomFacility { Room = rooms[4], Facility = airConditioning });

            var summer = new Offer
            {
                Title = "Summer escape",
                StartDate = DateTime.UtcNow.Date,
                EndDate = DateTime.UtcNow.Date.AddMonths(2),
                DiscountPercentage = 15m,
                IsActive = true
            };
            var longStay = new Offer
            {
                Title = "Long stay",
                StartDate = DateTime.UtcNow.Date,
                EndDate = DateTime.UtcNow.Date.AddMonths(6),
                DiscountPercentage = 10m,
                IsActive = true
            };
            db.Offers.AddRange(summer, longStay);
            db.Set<OfferRoom>().AddRange(
                new OfferRoom { Offer = summer, Room = rooms[2] },
                new OfferRoom { Offer = summer, Room = rooms[3] },
                new OfferRoom { Offer = longStay, Room = rooms[0] },
                new OfferRoom { Offer = longStay, Room = rooms[4] });

            await db.SaveChangesAsync();

            var checkIn = DateOnly.FromDateTime(DateTime.UtcNow.Date.AddDays(7));
            var checkOut = checkIn.AddDays(3);
            var reservation = new Reservation
            {
                UserId = guest.Id,
                CheckInDate = checkIn,
                CheckOutDate = checkOut,
                Status = ReservationStatus.Confirmed,
                TotalPrice = 3 * rooms[2].PricePerNight
            };
            reservation.ReservationRooms.Add(new ReservationRoom
            {
                RoomId = rooms[2].Id,
                PricePerNight = rooms[2].PricePerNight,
                NumberOfNights = 3
            });
            db.Reservations.Add(reservation);

            var past = new Reservation
            {
                UserId = guest.Id,
                CheckInDate = checkIn.AddDays(-20),
                CheckOutDate = checkIn.AddDays(-17),
                Status = ReservationStatus.Confirmed,
                TotalPrice = 3 * rooms[0].PricePerNight
            };
            past.ReservationRooms.Add(new ReservationRoom
            {
                RoomId = rooms[0].Id,
                PricePerNight = rooms[0].PricePerNight,
                NumberOfNights = 3
            });
            db.Reservations.Add(past);

            await db.SaveChangesAsync();

            db.Feedbacks.Add(new Feedback
            {
                UserId = guest.Id,
                RoomId = rooms[0].Id,
                ReservationId = past.Id,
                Rating = 5,
                Comment = "Clean room and a quiet night. The front desk was quick with the extra towels.",
                StaffResponse = "Thank you, we are glad the stay was comfortable.",
                StaffResponseAt = DateTime.UtcNow,
            });

            await db.SaveChangesAsync();

            _ = staff;
        }

        private static async Task<AppUser> EnsureUserAsync(
            UserManager<AppUser> users,
            string userName,
            string email,
            string firstName,
            string lastName,
            string role)
        {
            var user = await users.FindByNameAsync(userName);
            if (user is not null) return user;

            user = new AppUser
            {
                UserName = userName,
                Email = email,
                EmailConfirmed = true,
                FirstName = firstName,
                LastName = lastName,
            };

            var created = await users.CreateAsync(user, "Passw0rd!");
            if (!created.Succeeded)
                throw new InvalidOperationException(
                    $"Could not create the demo user '{userName}': {string.Join("; ", created.Errors.Select(e => e.Description))}");

            await users.AddToRoleAsync(user, role);
            return user;
        }
    }
}
