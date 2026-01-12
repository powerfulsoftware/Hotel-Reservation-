using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Otel.Data;
using Otel.Data.Entities;
using Otel.Models.ViewModel;

namespace Otel.Controllers
{
    [Authorize(Roles = "Admin,Resepsiyon")]
    public class InventoryController : Controller
    {
        private readonly MyContext _MyContext;

        public InventoryController(MyContext context)
        {
            _MyContext = context;
        }
       
        [HttpGet]
        public IActionResult Index(DateTime? startDate, DateTime? endDate, int? roomTypeId)
        {
            // Tarih aralığı gelmezse varsayılan: bugün + 7 gün
            var today = DateTime.Today;
            var start = startDate ?? today;
            var end = endDate ?? today.AddDays(7);

        
            if (end < start)
                end = start;

            // Tüm oda tipleri ve odalar
            var roomTypes = _MyContext.RoomType
                .Include(rt => rt.Rooms) 
                .ToList();

            // Seçilen oda tipi için filtre
            if (roomTypeId != null)
            {
                roomTypes = roomTypes.Where(rt => rt.Id == roomTypeId.Value).ToList();
            }

            // Bu tarih aralığına çakışan tüm Booking'ler
            var bookings = _MyContext.Booking
                .Include(b => b.Room)
                    .ThenInclude(r => r!.RoomType)
                .Where(b => !b.IsCancelled &&
                    b.StartDate < end &&  
                    b.EndDate > start)
                .ToList();

            var model = new RoomInventoryFilterViewModel
            {
                StartDate = start,
                EndDate = end,
                RoomTypeId = roomTypeId
            };

            // Oda tipleri liste için ViewBag
            ViewBag.RoomTypeList = new SelectList(
               _MyContext.RoomType.ToList(),
                "Id", "Adi", roomTypeId
            );

            // Gün gün dolaş
            for (var date = start; date <= end; date = date.AddDays(1))
            {
                foreach (var rt in roomTypes)
                {
                    // Bu oda tipine ait toplam oda sayısı
                    var totalRooms = rt.Rooms!.Count;

                    // Bu tarihte, bu oda tipine ait dolu oda sayısı
                    // Bir oda, o gün şu şartla dolu sayılır: booking.StartDate <= date < booking.EndDate
                    var soldRooms = bookings
                        .Where(b =>
                            b.Room!.RoomTypeId == rt.Id &&
                            b.StartDate <= date &&
                            b.EndDate > date)
                        .Select(b => b.RoomId)
                        .Distinct()
                        .Count();

                    var available = totalRooms - soldRooms;
                    if (available < 0) available = 0;

                    model.Items.Add(new RoomInventoryItemViewModel
                    {
                        Date = date,
                        RoomTypeId = rt.Id,
                        RoomTypeName = rt.Adi!,
                        TotalRooms = totalRooms,
                        SoldRooms = soldRooms,
                        AvailableRooms = available
                    });
                }
            }

            return View(model);
        }
    }
}
