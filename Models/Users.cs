namespace ParkingLot.Models
{
    public class User
    {
        public int UserId { get; set; }
        public string UserName { get; set; } = "";
        public string Email { get; set; } = "";
        public string Password { get; set; } = "";
        public string? Description { get; set; }
        public string? Photo { get; set; }
        public string? Access { get; set; }
        public string? MainRole { get; set; }
    }

}
