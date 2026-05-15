using Atek_SeatHold_API.DTOs;
using Atek_SeatHold_API.Models;
using Atek_SeatHold_API.Services;
using Microsoft.AspNetCore.Mvc;

namespace Atek_SeatHold_API.Controllers
{
    [ApiController]
    [Route("holds")]
    public class HoldsController : ControllerBase
    {
        private readonly HoldService _holdService;

        public HoldsController(HoldService holdService)
        {
            _holdService = holdService;
        }

        [HttpPost]
        public ActionResult<HoldResponse> CreateHold(CreateHoldRequest request)
        {
            CreateHoldResult result = _holdService.CreateHold(
                request.SeatId,
                request.HeldBy,
                request.DurationMinutes
            );

            if (result.Status == CreateHoldStatus.InvalidInput)
            {
                return (BadRequest(result.ErrorMessage));
            }
            if (result.Status == CreateHoldStatus.Conflict)
            {
                return (Conflict(result.ErrorMessage));
            }

            return (StatusCode(StatusCodes.Status201Created, ToResponse(result.Hold!)));
        }

        [HttpGet("{id:guid}")]
        public ActionResult<HoldResponse> GetHold(Guid id)
        {
            Hold? hold = _holdService.GetById(id);

            if (hold is null)
            {
                return (NotFound());
            }

            return (Ok(ToResponse(hold)));
        }

        // Maps internal Hold model to API response DTO
        private static HoldResponse ToResponse(Hold hold)
        {
            return (new HoldResponse
            {
                Id = hold.Id,
                SeatId = hold.SeatId,
                HeldBy = hold.HeldBy,
                CreatedAtUtc = hold.CreatedAtUtc,
                ExpiresAtUtc = hold.ExpiresAtUtc,
                IsActive = hold.IsActive(DateTime.UtcNow)
            });
        }
    }
}
