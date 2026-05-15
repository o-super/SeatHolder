using Atek_SeatHold_API.Models;
using System.Collections.Concurrent;

namespace Atek_SeatHold_API.Data
{
    public class InMemoryHoldStore : IHoldStore
    {
        private readonly ConcurrentDictionary<Guid, Hold> _holds = new();   // In Memory Database
        private readonly object _lock = new();                              // Protects the operation from concurrent requests

        public Hold? GetById(Guid id)
        {
            _holds.TryGetValue(id, out var hold);

            return (hold);
        }

        public bool TryAdd(Hold hold, DateTime utcNow)
        {
            lock (_lock) // Ensures check and insert happen atomically
            {
                bool seatAlreadyHeld = _holds.Values.Any(existingHold =>
                    existingHold.SeatId == hold.SeatId &&
                    existingHold.IsActive(utcNow));

                if (seatAlreadyHeld)
                {
                    return (false);
                }

                return (_holds.TryAdd(hold.Id, hold));
            }
        }
    }
}
