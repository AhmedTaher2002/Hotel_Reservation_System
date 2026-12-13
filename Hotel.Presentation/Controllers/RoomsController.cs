using Microsoft.AspNetCore.Http;
using AutoMapper;
using Hotel.Presentation.Helpers;
using Hotel.Presentation.ViewModels.Rooms;
using Hotel.Services.Dtos.Rooms;
using Hotel.Services.Interfaces;
using Hotel.Services.ResultPattern;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Hotel.Presentation.Controllers
{
    [ApiController]
    [Route("api/v1/rooms")]
    public class RoomsController(IRoomService roomService, IMapper mapper) : ControllerBase
    {
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetAll([FromQuery] GetAllRoomsWithPaginationViewModel query)
        {
            var result = await roomService.GetAllRooms(mapper.Map<GetAllRoomsWithPaginationDto>(query));
            if (!result.IsSuccess) return ApiResults.From(this, result);

            return Ok(new PagedResult<GetAllRoomsResponseViewModel>
            {
                Items = mapper.Map<List<GetAllRoomsResponseViewModel>>(result.Data),
                PageNumber = query.PageNumber,
                PageSize = query.PageSize
            });
        }

        [HttpGet("{id:guid}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetById(Guid id)
        {
            var result = await roomService.GetRoomByIdAsync(id);
            if (!result.IsSuccess) return ApiResults.From(this, result);
            return Ok(mapper.Map<GetRoomViewModel>(result.Data));
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Staff")]
        public async Task<IActionResult> Create([FromBody] AddRoomViewModel body)
        {
            var result = await roomService.AddRoomAsync(mapper.Map<AddRoomDto>(body));
            return result.IsSuccess ? StatusCode(StatusCodes.Status201Created) : ApiResults.From(this, result);
        }

        [HttpPut("{id:guid}")]
        [Authorize(Roles = "Admin,Staff")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateRoomViewModel body)
        {
            var result = await roomService.UpdateRoomAsync(id, mapper.Map<UpdateRoomDto>(body));
            return result.IsSuccess ? NoContent() : ApiResults.From(this, result);
        }

        [HttpDelete("{id:guid}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await roomService.DeleteRoomAsync(id);
            return result.IsSuccess ? NoContent() : ApiResults.From(this, result);
        }

        /// <summary>Answers whether the room is free for the given stay, which is what the booking screen asks.</summary>
        [HttpGet("{id:guid}/availability")]
        [AllowAnonymous]
        public async Task<IActionResult> Availability(Guid id, [FromQuery] DateOnly? checkIn, [FromQuery] DateOnly? checkOut, [FromQuery] int? stayDays)
        {
            var result = await roomService.CheckRoomAvailableAsync(id, checkIn, checkOut, stayDays);
            if (result.IsSuccess) return Ok(new { roomId = id, available = true });
            if (result.Error.Code == ErrorCode.NotAvailable) return Ok(new { roomId = id, available = false });
            return ApiResults.From(this, result);
        }
    }
}
