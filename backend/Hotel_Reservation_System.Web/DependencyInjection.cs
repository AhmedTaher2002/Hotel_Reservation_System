using System.Reflection;
using System.Text;
using FluentValidation;
using FluentValidation.AspNetCore;
using Hotel.Domain.Contracts;
using Hotel.Domain.Entities;
using Hotel.Persistence.Data.Contexts;
using Hotel.Persistence.Executor;
using Hotel.Persistence.Repositories;
using Hotel.Presentation;
using Hotel.Presentation.Controllers;
using Hotel.Presentation.Mapper.Account;
using Hotel.Presentation.Mapper.Rooms;
using Hotel.Services.Interfaces;
using Hotel.Services.Mapper.Facilities;
using Hotel.Services.Mapper.Offers;
using Hotel.Services.Mapper.Rooms;
using Hotel.Services.Rooms;
using Hotel.Services.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

namespace Hotel_Reservation_System.Web
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddWebServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddControllers().AddApplicationPart(typeof(RoomsController).Assembly);

            services.AddProblemDetails();

            services.AddDbContext<AppDbContext>(options => ConfigureDatabase(options, configuration));

            services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            services.AddScoped<IRoomService, RoomService>();
            services.AddScoped<IRoomRepository, RoomRepository>();
            services.AddScoped<IReservationService, ReservationService>();
            services.AddScoped<IOfferService, OfferService>();
            services.AddScoped<IFacilityService, FacilityService>();
            services.AddScoped<IFeedBackService, FeedBackService>();
            services.AddScoped<IAsyncQueryExecutor, EfAsyncQueryExecutor>();
            services.AddScoped<IAccountServices, AccountServices>();

            services.AddCors(options => options.AddDefaultPolicy(policy =>
                policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod()));

            services
                .AddSwaggerConfiguration()
                .AddMapperConfiguration()
                .AddFluentValidationConfiguration()
                .AddIdentityServices()
                .AddAuthenticationConfiguration(configuration);

            return services;
        }

        /// <summary>
        /// One switch for the database. SQL Server in production, SQLite for a local run and for the tests,
        /// so a machine without a database server can still start the app and see every screen.
        /// </summary>
        private static void ConfigureDatabase(DbContextOptionsBuilder options, IConfiguration configuration)
        {
            var provider = configuration["Database:Provider"] ?? "SqlServer";
            var connectionString = configuration.GetConnectionString("DefaultConnection");

            if (string.Equals(provider, "Sqlite", StringComparison.OrdinalIgnoreCase))
            {
                options.UseSqlite(string.IsNullOrWhiteSpace(connectionString)
                    ? "Data Source=hotel-dev.db"
                    : connectionString);
                return;
            }

            if (string.IsNullOrWhiteSpace(connectionString))
                throw new InvalidOperationException("ConnectionStrings:DefaultConnection is missing.");

            options.UseSqlServer(connectionString);
        }

        public static IServiceCollection AddSwaggerConfiguration(this IServiceCollection services)
        {
            services.AddEndpointsApiExplorer();
            services.AddSwaggerGen(options =>
            {
                options.SwaggerDoc("v1", new OpenApiInfo { Title = "Hotel Reservation System API", Version = "v1" });
                options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    Type = SecuritySchemeType.Http,
                    Scheme = "bearer",
                    BearerFormat = "JWT",
                    In = ParameterLocation.Header,
                    Description = "Paste the accessToken returned by POST /api/v1/auth/login."
                });
                options.AddSecurityRequirement(new OpenApiSecurityRequirement
                {
                    {
                        new OpenApiSecurityScheme
                        {
                            Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
                        },
                        Array.Empty<string>()
                    }
                });
            });
            return services;
        }

        public static IServiceCollection AddMapperConfiguration(this IServiceCollection services)
        {
            services.AddAutoMapper(typeof(RoomDtoProfile).Assembly);
            services.AddAutoMapper(typeof(OfferDtoProfile).Assembly);
            services.AddAutoMapper(typeof(RoomViewModelProfile).Assembly);
            services.AddAutoMapper(typeof(FacilityDtoProfile).Assembly);
            services.AddAutoMapper(typeof(AccountViewModelProfile).Assembly);
            services.AddAutoMapper(typeof(CommonInfo).Assembly);
            return services;
        }

        public static IServiceCollection AddFluentValidationConfiguration(this IServiceCollection services)
        {
            services.AddFluentValidationAutoValidation()
                .AddValidatorsFromAssemblyContaining<Hotel.Presentation.Validations.Account.LoginRequestViewModelValidator>();
            return services;
        }

        private static IServiceCollection AddIdentityServices(this IServiceCollection services)
        {
            services.AddIdentityCore<AppUser>(options =>
                {
                    options.User.RequireUniqueEmail = true;
                    options.Password.RequiredLength = 8;
                    options.Password.RequireNonAlphanumeric = false;
                    options.Password.RequireUppercase = false;
                })
                .AddRoles<IdentityRole<Guid>>()
                .AddEntityFrameworkStores<AppDbContext>()
                .AddDefaultTokenProviders();
            return services;
        }

        public static IServiceCollection AddAuthenticationConfiguration(this IServiceCollection services, IConfiguration configuration)
        {
            var key = configuration["Jwt:Key"];
            if (string.IsNullOrWhiteSpace(key) || key.Length < 32)
                throw new InvalidOperationException("Jwt:Key is missing or shorter than 32 characters.");

            services.AddAuthentication(options =>
                {
                    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                })
                .AddJwtBearer(options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,
                        ValidIssuer = configuration["Jwt:Issuer"],
                        ValidAudience = configuration["Jwt:Audience"],
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key))
                    };
                });

            services.AddAuthorization();
            return services;
        }
    }
}
