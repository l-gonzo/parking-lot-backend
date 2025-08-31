namespace ParkingLot.Models
{
    public class Vehicle
    {
        public int VehicleId { get; set; }
        public string LicensePlate { get; set; } = "";
        public int VehicleTypeId { get; set; }
        public int OwnerId { get; set; }
        public string? VehicleType { get; set; }
        public string? Description { get; set; }
        public bool? IsInside { get; set; }
        public string? Barcode { get; set; }
    }
}