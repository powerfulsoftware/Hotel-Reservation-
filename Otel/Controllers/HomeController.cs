using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Otel.Data;
using Otel.Data.Entities;
using Otel.Models;
using Otel.Models.ViewModel;
using System.Diagnostics;
using Microsoft.EntityFrameworkCore;

namespace Otel.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly MyContext _MyContext;

        public HomeController(ILogger<HomeController> logger, MyContext context)
        {
            _logger = logger;
            _MyContext = context;
        }

        public IActionResult Index()
        {
            var today = DateTime.Today;

            var totalBookings = _MyContext.Booking.Count();
            var activeBookings = _MyContext.Booking.Count(b => !b.IsCancelled);

            var todayArrivals = _MyContext.Booking
                .Include(b => b.Room)
                .Include(b => b.BookingGuests).ThenInclude(bg => bg.Guest)
                .Where(b => b.StartDate == today && !b.IsCancelled)
                .ToList();

            var todayDepartures = _MyContext.Booking
                .Include(b => b.Room)
                .Include(b => b.BookingGuests).ThenInclude(bg => bg.Guest)
                .Where(b => b.EndDate == today && !b.IsCancelled)
                .ToList();

            var totalGuests = _MyContext.Guest.Count();

            var rooms = _MyContext.Room.ToList();
            var totalRooms = rooms.Count;
            var availableRooms = rooms.Count(r => r.Status == RoomStatus.Available);
            var dirtyRooms = rooms.Count(r => r.Status == RoomStatus.Dirty);
            var occupiedRooms = rooms.Count(r => r.Status == RoomStatus.Occupied);

            var model = new DashboardViewModel
            {
                TotalBookings = totalBookings,
                ActiveBookings = activeBookings,
                TodayCheckInCount = todayArrivals.Count,
                TodayCheckOutCount = todayDepartures.Count,
                TotalGuests = totalGuests,
                TotalRooms = totalRooms,
                AvailableRooms = availableRooms,
                DirtyRooms = dirtyRooms,
                OccupiedRooms = occupiedRooms,
                TodayArrivals = todayArrivals,
                TodayDepartures = todayDepartures
            };

            return View(model);
        }

       

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
