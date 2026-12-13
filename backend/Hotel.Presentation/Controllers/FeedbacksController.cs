using Microsoft.AspNetCore.Http;
using System.Security.Claims;
using AutoMapper;
using Hotel.Presentation.Helpers;
using Hotel.Presentation.ViewModels.FeedBack;
using Hotel.Services.Dtos.FeedBack;
using Hotel.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Hotel.Presentation.Controllers
{
    [ApiController]
    [Route("api/v1/feedbacks")]
    public class FeedbacksController(IFeedBackService feedbackService, IMapper mapper) : ControllerBase
    {
        [HttpGet]
        [Authorize(Roles = "Admin,Staff")]
        public async Task<IActionResult> GetAll([FromQuery] GetAllFeedbacksWithPaginationViewModel query)
        {
            var result = await feedbackService.GetAllFeedbackAsync(mapper.Map<GetAllFeedbackWithPaginationDto>(query));
            if (!result.IsSuccess) return ApiResults.From(this, result);

            return Ok(new PagedResult<GetFeedbackResponseViewModel>
            {
                Items = mapper.Map<List<GetFeedbackResponseViewModel>>(result.Data),
                PageNumber = query.PageNumber,
                PageSize = query.PageSize
            });
        }

        [HttpGet("{id:guid}")]
        [Authorize]
        public async Task<IActionResult> GetById(Guid id)
        {
            var result = await feedbackService.GetFeedbackByIdAsync(id);
            if (!result.IsSuccess) return ApiResults.From(this, result);

            var feedback = mapper.Map<GetFeedbackResponseViewModel>(result.Data);
            if (User.IsInRole("Guest") && feedback.UserId != CurrentUserId()) return Forbid();

            return Ok(feedback);
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Create([FromBody] AddFeedBackViewModel body)
        {
            var userId = CurrentUserId();
            if (userId is null) return Unauthorized();

            var result = await feedbackService.AddFeedBackAsync(mapper.Map<AddFeedBackDto>(body), userId.Value);
            return result.IsSuccess ? StatusCode(StatusCodes.Status201Created) : ApiResults.From(this, result);
        }

        [HttpDelete("{id:guid}")]
        [Authorize]
        public async Task<IActionResult> Delete(Guid id)
        {
            var userId = CurrentUserId();
            if (userId is null) return Unauthorized();

            var result = await feedbackService.DeleteFeedBackAsync(id, userId.Value);
            return result.IsSuccess ? NoContent() : ApiResults.From(this, result);
        }

        /// <summary>The front desk answers a review. Only staff and admins reach this.</summary>
        [HttpPost("{id:guid}/response")]
        [Authorize(Roles = "Admin,Staff")]
        public async Task<IActionResult> Respond(Guid id, [FromBody] AddStaffResponseViewModel body)
        {
            var staffId = CurrentUserId();
            if (staffId is null) return Unauthorized();

            var result = await feedbackService.AddStaffResponse(id, mapper.Map<AddStaffResponseDto>(body), staffId.Value);
            return result.IsSuccess ? NoContent() : ApiResults.From(this, result);
        }

        private Guid? CurrentUserId()
        {
            var raw = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return Guid.TryParse(raw, out var id) ? id : null;
        }
    }
}
