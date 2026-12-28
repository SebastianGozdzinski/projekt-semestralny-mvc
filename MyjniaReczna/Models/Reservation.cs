namespace MyjniaReczna.Models
{
    public class Reservation
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public ReservationStatus Status { get; set; }
        public decimal Price { get; set; }
        public string LicensePlate { get; set; } = "";
        public string CarModel { get; set; } = "";
        public string? Notes { get; set; }
        public DateTime CreatedAt { get; set; }

        public string UserId { get; set; } = "";
        public AppUser User { get; set; } = null!;

        public int ServiceId { get; set; }
        public Service Service { get; set; } = null!;

        public int? TimeSlotId { get; set; }
        public TimeSlot? TimeSlot { get; set; }

        public bool CanBeChanged()
        {
            bool isActive = Status == ReservationStatus.Pending || Status == ReservationStatus.Approved;
            return isActive && Date > DateTime.Now;
        }
    }
}
