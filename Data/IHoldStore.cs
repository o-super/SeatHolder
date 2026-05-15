using Atek_SeatHold_API.Models;

namespace Atek_SeatHold_API.Data
{
    public interface IHoldStore
    {
        Hold? GetById(Guid id);
        bool TryAdd(Hold hold, DateTime utcNow);
    }
}
