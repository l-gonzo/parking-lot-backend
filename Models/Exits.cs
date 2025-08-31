namespace ParkingLot.Models
{
    public class Exits
    {
        public int ExitId { get; set; }
        public int UserId { get; set; }
        public int Folio { get; set; }
        public int VehicleId { get; set; }
        public DateTime ExitDate { get; set; }
        public int ExitGateNumber { get; set; }
        public double TotalFee { get; set; }
        public DateTime? EntryDate { get; set; }
    }
}