using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Otel.Data;
using Otel.Data.Entities;

namespace Otel.Controllers
{
    [Authorize(Roles = "Admin,Resepsiyon")]
    public class HousekeepingController : Controller
    {
        private readonly MyContext _MyContext;

        public HousekeepingController(MyContext context)
        {
            _MyContext = context;
        }
        // Temizlik bekleyen odalar listesi
        [HttpGet]
        public IActionResult Index()
        {
            var rooms = _MyContext.Room
                .Include(r => r.RoomType)
                .Where(r => r.Status == RoomStatus.Dirty || r.Status == RoomStatus.Cleaning)
                .ToList();

            return View(rooms);
        }
        // Oda temizlendi -> AVAILABLE
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult MarkAsClean(int id)
        {
            var room = _MyContext.Room.FirstOrDefault(r => r.Id == id);
            if (room == null)
                return NotFound();

            room.Status = RoomStatus.Available;   // Temizlik sonrası AVAILABLE
            _MyContext.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}
