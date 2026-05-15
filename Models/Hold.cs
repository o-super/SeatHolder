namespace Atek_SeatHold_API.Models
{
    public class Hold
    {
        public Guid Id { get; set; }
        public required string SeatId { get; set; }
        public required string HeldBy { get; set; }
        public DateTime CreatedAtUtc { get; set; }
        public DateTime ExpiresAtUtc { get; set; }
        public bool IsActive(DateTime utcNow)
        {
            return (ExpiresAtUtc > utcNow);
        }
    }
}