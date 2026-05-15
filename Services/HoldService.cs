using Atek_SeatHold_API.Data;
using Atek_SeatHold_API.Models;

namespace Atek_SeatHold_API.Services
{
    public enum CreateHoldStatus
    {
        Success,
        InvalidInput,
        Conflict
    }
    public readonly record struct CreateHoldResult(
        CreateHoldStatus    Status,
        Hold?               Hold,
        string?             ErrorMessage
    );

    public class HoldService
    {
        private readonly IHoldStore _holdStore;

        public HoldService(IHoldStore holdStore)
        {
            _holdStore = holdStore;
        }

        public Hold? GetById(Guid id)
        {
            return (_holdStore.GetById(id));
        }

        public CreateHoldResult CreateHold(string? seatId, string? heldBy, int durationMinutes)
        {
            if (string.IsNullOrWhiteSpace(seatId))
            {
                return (new CreateHoldResult(CreateHoldStatus.InvalidInput, null, "SeatId is required."));
            }
            if (string.IsNullOrWhiteSpace(heldBy))
            {
                return (new CreateHoldResult(CreateHoldStatus.InvalidInput, null, "HeldBy is required."));
            }
            if (durationMinutes <= 0)
            {
                return (new CreateHoldResult(CreateHoldStatus.InvalidInput, null, "DurationMinutes must be greater than zero."));
            }

            // Capture once so CreatedAtUtc and ExpiresAtUtc are based on the same timestamp
            var utcNow = DateTime.UtcNow;

            Hold NewHold = new Hold
            {
                Id = Guid.NewGuid(),
                SeatId = seatId,
                HeldBy = heldBy,
                CreatedAtUtc = utcNow,
                ExpiresAtUtc = utcNow.AddMinutes(durationMinutes)
            };

            if (!_holdStore.TryAdd(NewHold, utcNow))
            {
                return (new CreateHoldResult(CreateHoldStatus.Conflict, null, "Seat is already actively held."));
            }

            return (new CreateHoldResult(CreateHoldStatus.Success, NewHold, null));
        }
    }
}
