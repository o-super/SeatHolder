namespace Atek_SeatHold_API.DTOs
{
    public class CreateHoldRequest
    {
        public string? SeatId { get; set; }
        public string? HeldBy { get; set; }
        public int DurationMinutes { get; set; }
    }
}
