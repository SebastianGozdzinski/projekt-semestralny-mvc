namespace MyjniaReczna.Models
{
    public class TimeSlot
    {
        public int Id { get; set; }
        public DateTime StartsAt { get; set; }
        public int DurationMinutes { get; set; }
        public Reservation? Reservation { get; set; }

        public DateTime EndsAt => StartsAt.AddMinutes(DurationMinutes);
    }
}
