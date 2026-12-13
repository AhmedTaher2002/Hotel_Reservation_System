using Microsoft.AspNetCore.Http;
using AutoMapper;
using Hotel.Presentation.Helpers;
using Hotel.Presentation.ViewModels.Facility;
using Hotel.Services.Dtos.Facility;
using Hotel.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Hotel.Presentation.Controllers
{
    [ApiController]
    [Route("api/v1/facilities")]
    public class FacilitiesController(IFacilityService facilityService, IMapper mapper) : ControllerBase
    {
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetAll([FromQuery] GetAllFacilitiesWithPaginationViewModel query)
        {
            var result = await facilityService.GetAllFacilities(mapper.Map<GetAllFacilitiesWithPaginationDto>(query));
            if (!result.IsSuccess) return ApiResults.From(this, result);

            return Ok(new PagedResult<GetFacilityResponseViewModel>
            {
                Items = mapper.Map<List<GetFacilityResponseViewModel>>(result.Data),
                PageNumber = query.PageNumber,
                PageSize = query.PageSize
            });
        }

        [HttpGet("{id:guid}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetById(Guid id)
        {
            var result = await facilityService.GetFacilityByIdAsync(id);
            if (!result.IsSuccess) return ApiResults.From(this, result);
            return Ok(mapper.Map<GetFacilityResponseViewModel>(result.Data));
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Staff")]
        public async Task<IActionResult> Create([FromBody] AddFacilityViewModel body)
        {
            var result = await facilityService.AddFacilityAsync(mapper.Map<AddFacilityDto>(body));
            return result.IsSuccess ? StatusCode(StatusCodes.Status201Created) : ApiResults.From(this, result);
        }

        [HttpPut("{id:guid}")]
        [Authorize(Roles = "Admin,Staff")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateFacilityViewModel body)
        {
            var result = await facilityService.UpdateFacilityAsync(id, mapper.Map<UpdateFacilityDto>(body));
            return result.IsSuccess ? NoContent() : ApiResults.From(this, result);
        }

        [HttpDelete("{id:guid}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await facilityService.DeleteFacilityAsync(id);
            return result.IsSuccess ? NoContent() : ApiResults.From(this, result);
        }
    }
}
