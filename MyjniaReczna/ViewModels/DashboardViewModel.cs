using MyjniaReczna.Models;

namespace MyjniaReczna.ViewModels
{
    public class DashboardViewModel
    {
        public int ActiveCount { get; set; }
        public int PendingCount { get; set; }
        public int FreeSlotsCount { get; set; }
        public decimal MonthIncome { get; set; }
        public List<Reservation> TodayReservations { get; set; } = new();
        public List<ServiceStat> ServiceStats { get; set; } = new();
    }

    public class ServiceStat
    {
        public string Name { get; set; } = "";
        public int Count { get; set; }
    }
}
