using Microsoft.AspNetCore.Http;
using AutoMapper;
using Hotel.Presentation.Helpers;
using Hotel.Presentation.ViewModels.Offers;
using Hotel.Services.Dtos.Offer;
using Hotel.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Hotel.Presentation.Controllers
{
    [ApiController]
    [Route("api/v1/offers")]
    public class OffersController(IOfferService offerService, IMapper mapper) : ControllerBase
    {
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetAll([FromQuery] GetAllOffersWithPaginationViewModel query)
        {
            var result = await offerService.GetAllOffers(mapper.Map<GetAllOffersWithPaginationDto>(query));
            if (!result.IsSuccess) return ApiResults.From(this, result);

            return Ok(new PagedResult<GetOfferResponseViewModel>
            {
                Items = mapper.Map<List<GetOfferResponseViewModel>>(result.Data),
                PageNumber = query.PageNumber,
                PageSize = query.PageSize
            });
        }

        [HttpGet("{id:guid}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetById(Guid id)
        {
            var result = await offerService.GetOfferByIdAsync(id);
            if (!result.IsSuccess) return ApiResults.From(this, result);
            return Ok(mapper.Map<GetOfferResponseViewModel>(result.Data));
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Staff")]
        public async Task<IActionResult> Create([FromBody] AddOfferViewModel body)
        {
            var result = await offerService.AddOfferAsync(mapper.Map<AddOfferDto>(body));
            return result.IsSuccess ? StatusCode(StatusCodes.Status201Created) : ApiResults.From(this, result);
        }

        [HttpPut("{id:guid}")]
        [Authorize(Roles = "Admin,Staff")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateOfferViewModel body)
        {
            var result = await offerService.UpdateOfferAsync(id, mapper.Map<UpdateOfferDto>(body));
            return result.IsSuccess ? NoContent() : ApiResults.From(this, result);
        }

        [HttpDelete("{id:guid}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await offerService.DeleteOfferAsync(id);
            return result.IsSuccess ? NoContent() : ApiResults.From(this, result);
        }

        /// <summary>Puts a room on an offer. Kept as its own call because the offer itself does not change.</summary>
        [HttpPost("{id:guid}/rooms/{roomId:guid}")]
        [Authorize(Roles = "Admin,Staff")]
        public async Task<IActionResult> AssignRoom(Guid id, Guid roomId)
        {
            var result = await offerService.AssignOfferToRoom(id, roomId);
            return result.IsSuccess ? NoContent() : ApiResults.From(this, result);
        }
    }
}
