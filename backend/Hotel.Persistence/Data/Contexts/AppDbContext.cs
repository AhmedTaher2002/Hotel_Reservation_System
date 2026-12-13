using Hotel.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using System.Linq.Expressions;
using System.Reflection;

namespace Hotel.Persistence.Data.Contexts
{
    /// <summary>
    /// The one database context. Provider differences live here and nowhere else: the model is built
    /// for SQL Server in production and for SQLite when the app runs locally or under test, and the
    /// pieces that only SQL Server understands are dropped for SQLite instead of breaking it.
    /// </summary>
    public class AppDbContext : IdentityDbContext<AppUser, IdentityRole<Guid>, Guid>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        /// <summary>True when the context runs on the local SQLite file instead of SQL Server.</summary>
        public bool IsSqlite => Database.ProviderName?.Contains("Sqlite", StringComparison.OrdinalIgnoreCase) == true;

        public DbSet<Room> Rooms => Set<Room>();
        public DbSet<RoomType> RoomTypes => Set<RoomType>();
        public DbSet<RoomImage> RoomImages => Set<RoomImage>();
        public DbSet<Facility> Facilities => Set<Facility>();
        public DbSet<Reservation> Reservations => Set<Reservation>();
        public DbSet<ReservationRoom> ReservationRooms => Set<ReservationRoom>();
        public DbSet<Offer> Offers => Set<Offer>();
        public DbSet<Payment> Payments => Set<Payment>();
        public DbSet<Invoice> Invoices => Set<Invoice>();
        public DbSet<Feedback> Feedbacks => Set<Feedback>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<AppUser>().ToTable("User");
            modelBuilder.Entity<IdentityRole<Guid>>().ToTable("Role");
            modelBuilder.Entity<IdentityUserRole<Guid>>().ToTable("UserRole");

            // Tables this product does not use: no external logins, no claims, no tokens.
            modelBuilder.Ignore<IdentityRoleClaim<Guid>>();
            modelBuilder.Ignore<IdentityUserClaim<Guid>>();
            modelBuilder.Ignore<IdentityUserToken<Guid>>();
            modelBuilder.Ignore<IdentityUserLogin<Guid>>();

            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
            GuidDefaultValue(modelBuilder);
            CheckIsDeletedQueryFilter(modelBuilder);

            if (IsSqlite) MakeModelSqliteCompatible(modelBuilder);
        }

        /// <summary>SQL Server fills Guid keys itself; SQLite has no such function, so EF generates them client-side.</summary>
        private static void GuidDefaultValue(ModelBuilder modelBuilder)
        {
            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                var idProperty = entityType.FindProperty("Id");
                if (idProperty is not null && idProperty.ClrType == typeof(Guid))
                    idProperty.SetDefaultValueSql("NEWSEQUENTIALID()");
            }
        }

        /// <summary>Soft delete is a filter, not a convention, so it is applied to every entity that carries the flag.</summary>
        private static void CheckIsDeletedQueryFilter(ModelBuilder modelBuilder)
        {
            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                if (!typeof(BaseEntity).IsAssignableFrom(entityType.ClrType)) continue;

                var parameter = Expression.Parameter(entityType.ClrType, "e");
                var property = Expression.Property(parameter, nameof(BaseEntity.IsDeleted));
                var filter = Expression.Lambda(Expression.Equal(property, Expression.Constant(false)), parameter);

                modelBuilder.Entity(entityType.ClrType).HasQueryFilter(filter);
            }
        }

        /// <summary>
        /// Drops the SQL Server only parts of the model: NEWSEQUENTIALID(), GETUTCDATE() defaults and
        /// check constraints written in T-SQL. The same rules are enforced in the services, so the
        /// local database and the tests behave like production for everything a user can reach.
        /// </summary>
        private static void MakeModelSqliteCompatible(ModelBuilder modelBuilder)
        {
            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                foreach (var constraint in entityType.GetCheckConstraints().ToList())
                    entityType.RemoveCheckConstraint(constraint.Name);

                foreach (var property in entityType.GetProperties())
                {
                    if (property.GetDefaultValueSql() is not null)
                        property.SetDefaultValueSql(null);
                }
            }
        }

        public override int SaveChanges()
        {
            StampAuditFields();
            return base.SaveChanges();
        }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            StampAuditFields();
            return base.SaveChangesAsync(cancellationToken);
        }

        /// <summary>Created and updated times are set once here, so no service has to remember them.</summary>
        private void StampAuditFields()
        {
            var now = DateTime.UtcNow;

            foreach (var entry in ChangeTracker.Entries<BaseEntity>())
            {
                if (entry.State == EntityState.Added)
                {
                    entry.Entity.CreatedAt ??= now;
                    entry.Entity.UpdatedAt ??= now;
                }
                else if (entry.State == EntityState.Modified)
                {
                    entry.Entity.UpdatedAt = now;
                }
            }
        }
    }
}
