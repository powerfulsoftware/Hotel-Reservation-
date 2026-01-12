using Otel.Data.Entities;

namespace Otel.Models.ViewModel
{
    public class DashboardViewModel
    {
        // Sayısal özetler
        public int TotalBookings { get; set; }
        public int ActiveBookings { get; set; }
        public int TodayCheckInCount { get; set; }
        public int TodayCheckOutCount { get; set; }
        public int TotalGuests { get; set; }
        public int TotalRooms { get; set; }
        public int AvailableRooms { get; set; }
        public int DirtyRooms { get; set; }
        public int OccupiedRooms { get; set; }

        // Bugün giriş yapacak rezervasyonlar
        public List<Booking> TodayArrivals { get; set; } = new();

        // Bugün çıkış yapacak rezervasyonlar
        public List<Booking> TodayDepartures { get; set; } = new();
    }
}
