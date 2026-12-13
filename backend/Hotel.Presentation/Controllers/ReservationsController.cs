using Microsoft.AspNetCore.Http;
using System.Security.Claims;
using AutoMapper;
using Hotel.Presentation.Helpers;
using Hotel.Presentation.ViewModels.Reservation;
using Hotel.Services.Dtos.Reservation;
using Hotel.Domain.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Hotel.Presentation.Controllers
{
    [ApiController]
    [Route("api/v1/reservations")]
    public class ReservationsController(IReservationService reservationService, IMapper mapper) : ControllerBase
    {
        /// <summary>A guest sees their own stays; staff and admins see the whole list.</summary>
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetAll([FromQuery] GetAllReservationsWithPaginationViewModel query)
        {
            var dto = mapper.Map<GetAllReservationsWithPaginationDto>(query);
            if (User.IsInRole("Guest"))
            {
                var userId = CurrentUserId();
                if (userId is null) return Unauthorized();
                dto.UserId = userId;
            }

            var result = await reservationService.GetAllReservations(dto);
            if (!result.IsSuccess) return ApiResults.From(this, result);

            return Ok(new PagedResult<GetReservationsResponseViewModel>
            {
                Items = mapper.Map<List<GetReservationsResponseViewModel>>(result.Data),
                PageNumber = query.PageNumber,
                PageSize = query.PageSize
            });
        }

        [HttpGet("{id:guid}")]
        [Authorize]
        public async Task<IActionResult> GetById(Guid id)
        {
            var result = await reservationService.GetReservationAsync(id);
            if (!result.IsSuccess) return ApiResults.From(this, result);

            var reservation = mapper.Map<GetReservationViewModel>(result.Data);
            if (User.IsInRole("Guest") && reservation.UserId != CurrentUserId()) return Forbid();

            return Ok(reservation);
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Create([FromBody] AddReservationViewModel body)
        {
            // A guest books for themselves. Staff book on behalf of a guest, so they send the user id.
            if (User.IsInRole("Guest"))
            {
                var userId = CurrentUserId();
                if (userId is null) return Unauthorized();
                body.UserId = userId.Value;
            }

            var result = await reservationService.AddReservationAsync(mapper.Map<AddReservationDto>(body));
            return result.IsSuccess ? StatusCode(StatusCodes.Status201Created) : ApiResults.From(this, result);
        }

        [HttpPost("{id:guid}/cancel")]
        [Authorize]
        public async Task<IActionResult> Cancel(Guid id)
        {
            if (User.IsInRole("Guest"))
            {
                var existing = await reservationService.GetReservationAsync(id);
                if (!existing.IsSuccess) return ApiResults.From(this, existing);
                if (existing.Data.UserId != CurrentUserId()) return Forbid();
            }

            var result = await reservationService.CancelReservation(id);
            return result.IsSuccess ? NoContent() : ApiResults.From(this, result);
        }

        private Guid? CurrentUserId()
        {
            var raw = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return Guid.TryParse(raw, out var id) ? id : null;
        }
    }
}
