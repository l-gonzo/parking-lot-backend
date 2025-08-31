namespace ParkingLot.Models
{
    public class Entries
    {
        public int Folio { get; set; }
        public int VehicleId { get; set; }
        public int UserId { get; set; }
        public DateTime EntryDate { get; set; } 
        public int EntryGateNumber { get; set; }
        public string Barcode { get; set; } = "";
    }
}