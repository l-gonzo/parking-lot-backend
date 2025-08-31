namespace ParkingLot.Models
{
    public class ParkingSpot
    {
        public int ParkingSpotId { get; set; }
        public string? Location { get; set; }
        public bool IsOccupied { get; set; }
        public DateTime? OccupiedSince { get; set; }
        public DateTime? OccupiedUntil { get; set; }
        public int UserId { get; set; } // Foreign key to User
    }
}