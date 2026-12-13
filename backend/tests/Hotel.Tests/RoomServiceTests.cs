using AutoMapper;
using Hotel.Domain.Contracts;
using Hotel.Domain.Entities;
using Hotel.Persistence.Data.Contexts;
using Hotel.Persistence.Executor;
using Hotel.Persistence.Repositories;
using Hotel.Services.Dtos.Rooms;
using Hotel.Services.Mapper.Rooms;
using Hotel.Services.ResultPattern;
using Hotel.Services.Rooms;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Hotel.Tests;

/// <summary>
/// The room rules, run against a real SQLite database so the query filters and the
/// relationships behave the way they do in the app instead of against a stub.
/// </summary>
public sealed class RoomServiceTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly AppDbContext _db;
    private readonly RoomService _rooms;

    public RoomServiceTests()
    {
        _connection = new SqliteConnection("Data Source=:memory:");
        _connection.Open();

        _db = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>().UseSqlite(_connection).Options);
        _db.Database.EnsureCreated();

        var mapper = new MapperConfiguration(config => config.AddProfile<RoomDtoProfile>()).CreateMapper();
        _rooms = new RoomService(
            new GenericRepository<Room>(_db),
            new RoomRepository(_db),
            new EfAsyncQueryExecutor(),
            mapper);
    }

    [Fact]
    public async Task Adding_a_room_number_twice_is_refused()
    {
        var type = await SeedRoomTypeAsync();
        var first = await _rooms.AddRoomAsync(new AddRoomDto { RoomNumber = 101, PricePerNight = 90m, RoomTypeId = type.Id });
        await _db.SaveChangesAsync();
        Assert.True(first.IsSuccess);

        var second = await _rooms.AddRoomAsync(new AddRoomDto { RoomNumber = 101, PricePerNight = 120m, RoomTypeId = type.Id });

        Assert.False(second.IsSuccess);
        Assert.Equal(ErrorCode.AlreadyExists, second.Error.Code);
    }

    [Fact]
    public async Task Asking_for_a_room_that_does_not_exist_answers_not_found()
    {
        var result = await _rooms.GetRoomByIdAsync(Guid.NewGuid());

        Assert.False(result.IsSuccess);
        Assert.Equal(ErrorCode.NotFound, result.Error.Code);
    }

    [Fact]
    public async Task A_room_is_read_back_with_its_type_and_its_facilities()
    {
        var type = await SeedRoomTypeAsync();
        var wifi = new Facility { Name = "Wi-Fi" };
        _db.Facilities.Add(wifi);
        var room = new Room { RoomNumber = 202, PricePerNight = 150m, RoomType = type, Description = "Corner room" };
        _db.Rooms.Add(room);
        await _db.SaveChangesAsync();
        _db.Set<RoomFacility>().Add(new RoomFacility { RoomId = room.Id, FacilityId = wifi.Id });
        await _db.SaveChangesAsync();

        var result = await _rooms.GetRoomByIdAsync(room.Id);

        Assert.True(result.IsSuccess);
        Assert.Equal("Deluxe", result.Data.RoomTypeName);
        Assert.Contains("Wi-Fi", result.Data.Facilities);
    }

    private async Task<RoomType> SeedRoomTypeAsync()
    {
        var type = new RoomType { Name = "Deluxe", MaxGuests = 3 };
        _db.RoomTypes.Add(type);
        await _db.SaveChangesAsync();
        return type;
    }

    public void Dispose()
    {
        _db.Dispose();
        _connection.Dispose();
    }
}
