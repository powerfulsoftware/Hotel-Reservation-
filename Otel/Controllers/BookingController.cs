using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Otel.Data;
using Otel.Data.Entities;

namespace Otel.Controllers
{
    
    public class BookingController : Controller
    {
        private readonly MyContext _myContext;
        public BookingController(MyContext myContext)
        {
            _myContext = myContext;
        }

        [Authorize(Roles = "Admin,Resepsiyon")]
        public IActionResult Index()
        {

            var bookings = _myContext.Booking
         .Include(b => b.BookingGuests)
             .ThenInclude(bg => bg.Guest)
         .Include(b => b.Room)
         .ToList();
            return View(bookings);
        }
        [Authorize(Roles = "Admin,Resepsiyon")]
        public IActionResult Edit(int id)
        {

            var booking = _myContext.Booking.Include(b => b.BookingGuests).ThenInclude(bg => bg.Guest).FirstOrDefault(b => b.Id == id);

            if (booking == null)
                return NotFound();

            ViewBag.RoomList = new SelectList(_myContext.Room.ToList(),"Id","Tum",booking.RoomId);

            return View(booking);

        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Resepsiyon")]
        public IActionResult Edit(Booking booking, int[] bookingGuestIds, decimal[] guestAmounts)
        {

            // Tarih kontrolü
            if (booking.EndDate <= booking.StartDate)
            {
                ModelState.AddModelError(string.Empty, "Bitiş tarihi, başlangıç tarihinden büyük olmalıdır.");
            }

            // Aynı oda ve çakışan tarih aralığı var mı?
            bool hasConflict = _myContext.Booking.Any(b =>
                b.Id != booking.Id &&// Kendisini hariç tut
               !b.IsCancelled &&
                b.RoomId == booking.RoomId &&
                booking.StartDate < b.EndDate &&
                booking.EndDate > b.StartDate
            );

            if (hasConflict)
            {
                ModelState.AddModelError(string.Empty, "Seçtiğiniz oda bu tarihler arasında dolu.");
            }

            if (!ModelState.IsValid)
            {
                // Hatalı durumunda
                ViewBag.RoomList = new SelectList(_myContext.Room.ToList(), "Id", "Tum", booking.RoomId);

                // misafirleri tekrar doldurmak için Booking'i tekrar yüklemek
                var reloadBooking = _myContext.Booking
                    .Include(b => b.BookingGuests)
                        .ThenInclude(bg => bg.Guest)
                    .FirstOrDefault(b => b.Id == booking.Id);

                return View(reloadBooking ?? booking);
            }

            // DB'den mevcut booking'i çek
            var existingBooking = _myContext.Booking
                .Include(b => b.BookingGuests)
                .FirstOrDefault(b => b.Id == booking.Id);

            if (existingBooking == null)
                return NotFound();


            existingBooking.RoomId = booking.RoomId;
            existingBooking.StartDate = booking.StartDate;
            existingBooking.EndDate = booking.EndDate;

            decimal total = 0;

            for (int i = 0; i < bookingGuestIds.Length; i++)
            {
                int bgId = bookingGuestIds[i];
                decimal amount = guestAmounts[i];

                var bg = existingBooking.BookingGuests.FirstOrDefault(x => x.Id == bgId);
                if (bg != null)
                {
                    bg.Price = amount;
                    total += amount;
                }
            }


            existingBooking.TotalPrice = total;



            //_myContext.Booking.Update(booking);
            _myContext.SaveChanges();

            return RedirectToAction("Index");

        }
        [Authorize(Roles = "Admin,Resepsiyon")]
        public IActionResult Create()
        {
            ViewBag.RoomList = new SelectList(_myContext.Room.ToList(), "Id", "Tum");
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Resepsiyon")]
        public IActionResult Create(Booking booking)
        {
            // Tarih kontrolü
            if (booking.EndDate <= booking.StartDate)
            {
                ModelState.AddModelError(string.Empty, "Bitiş tarihi, başlangıç tarihinden büyük olmalıdır.");
            }

            // Aynı oda ve çakışan tarih aralığı var mı?
            bool hasConflict = _myContext.Booking.Any(b =>
                !b.IsCancelled &&
                b.RoomId == booking.RoomId &&
                booking.StartDate < b.EndDate &&
                booking.EndDate > b.StartDate
            );

            if (hasConflict)
            {
                ModelState.AddModelError(string.Empty, "Seçtiğiniz oda bu tarihler arasında dolu.");
            }

            if (!ModelState.IsValid)
            {
                // Hatalı durumunda
                ViewBag.RoomList = new SelectList(_myContext.Room.ToList(), "Id", "Tum", booking.RoomId);

                return View(booking);
            }

            _myContext.Booking.Add(booking);
            _myContext.SaveChanges();

            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Resepsiyon")]
        public IActionResult RemoveGuest(int bookingGuestId, int bookingId)
        {
            var bookingGuest = _myContext.BookingGuest.FirstOrDefault(bg => bg.Id == bookingGuestId && bg.BookingId == bookingId);

            if (bookingGuest != null)
            {
                _myContext.BookingGuest.Remove(bookingGuest);
                _myContext.SaveChanges();
            }

           
            return RedirectToAction("Edit", new { id = bookingId });
        }

        [HttpGet]
        [Authorize(Roles = "Admin,Resepsiyon")]
        public IActionResult AddGuest(int bookingId)
        {
            var model = new GuestForBookingViewModel
            {
                BookingId = bookingId
            };

            return View(model);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Resepsiyon")]
        public IActionResult AddGuest(GuestForBookingViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }


            if (model.TC == null || model.TC.Length != 11 || !model.TC.All(char.IsDigit))
            {
                ModelState.AddModelError("TC", "TC 11 haneli sayısal bir değer olmalıdır.");
                return View(model);
            }


            // Önce TC'ye göre misafir var mı bak
            var guest = _myContext.Guest.FirstOrDefault(g => g.TC == model.TC);

            if (guest == null)
            {
                // YOKSA: yeni misafir oluştur
                guest = new Guest
                {
                    TC = model.TC,
                    Adi = model.Adi,
                    Soyadi = model.Soyadi,
                    Telefon = model.Telefon,
                    Age = model.Age
                };

                _myContext.Guest.Add(guest);
                _myContext.SaveChanges();
            }
            else
            {
                // VARSA: misafir bilgilerini güncelle
                guest.Adi = model.Adi;
                guest.Soyadi = model.Soyadi;
                guest.Telefon = model.Telefon;
                guest.Age = model.Age;

                _myContext.Guest.Update(guest);
                _myContext.SaveChanges();
            }


            // İlgili booking'i, oda bilgisiyle birlikte çek
            var booking = _myContext.Booking
                .Include(b => b.Room)
                .Include(b => b.BookingGuests)
                .FirstOrDefault(b => b.Id == model.BookingId);

            if (booking == null)
            {
                ModelState.AddModelError("", "Rezervasyon bulunamadı.");
                return View(model);
            }



            bool exists = _myContext.BookingGuest.Any(bg =>
                bg.BookingId == model.BookingId &&
                bg.GuestId == guest.Id
            );

            if (!exists)
            {
                // ----- FİYAT HESAPLAMA BAŞLANGIÇ -----

                // Gece sayısı
                var nightsDouble = (booking.EndDate - booking.StartDate).TotalDays;
                var nights = (int)Math.Max(1, nightsDouble); // en az 1 gece

                // Odanın fiyatlandırmalarından, misafirin yaşına uygun olanı bul
                var pricing = _myContext.RoomPricing
                    .FirstOrDefault(rp =>
                        rp.RoomId == booking.RoomId &&
                        guest.Age >= rp.Age1 &&
                        guest.Age <= rp.Age2);

                decimal perNight = pricing?.Pricing ?? 0m;
                decimal guestPrice = perNight * nights;

                // ----- FİYAT HESAPLAMA BİTİŞ -----

                var bookingGuest = new BookingGuest
                {
                    BookingId = model.BookingId,
                    GuestId = guest.Id,
                    Price = guestPrice
                };

                booking.TotalPrice += guestPrice;


                _myContext.BookingGuest.Add(bookingGuest);
                _myContext.SaveChanges();
            }


            return RedirectToAction("Edit", "Booking", new { id = model.BookingId });
        }

        [HttpGet]
        [Authorize(Roles = "Admin,Resepsiyon")]
        public IActionResult GetGuestByTc(string tc)
        {
            if (string.IsNullOrWhiteSpace(tc))
                return Json(new { found = false });

            var guest = _myContext.Guest.FirstOrDefault(g => g.TC == tc);

            if (guest == null)
                return Json(new { found = false });

            return Json(new
            {
                found = true,
                data = new
                {
                    id = guest.Id,
                    adi = guest.Adi,
                    soyadi = guest.Soyadi,
                    telefon = guest.Telefon,
                    age = guest.Age
                }
            });
        }


        [HttpGet]
        [Authorize(Roles = "Admin,Resepsiyon")]
        public IActionResult Cancel(int id)
        {
            var booking = _myContext.Booking
                .Include(b => b.Room)
                .FirstOrDefault(b => b.Id == id);

            if (booking == null)
                return NotFound();

            return View(booking);  
        }
        [HttpPost, ActionName("Cancel")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Resepsiyon")]
        public IActionResult CancelConfirmed(int id)
        {
            var booking = _myContext.Booking
                .Include(b => b.BookingGuests)
                .FirstOrDefault(b => b.Id == id);

            if (booking == null)
                return NotFound();

            // rezervasyon iptal
            booking.IsCancelled = true;



            // İptal edilen rezervasyondan sonra oda temizlik bekliyor
            if (booking.Room != null)
            {
                booking.Room.Status = RoomStatus.Dirty;
            }


            _myContext.SaveChanges();

            return RedirectToAction("Index");
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Resepsiyon")]
        public IActionResult CheckIn(int id)
        {
            var booking = _myContext.Booking
                .Include(b => b.Room)
                .FirstOrDefault(b => b.Id == id);

            if (booking == null)
                return NotFound();

            if (booking.IsCancelled)
            {
                TempData["BookingError"] = "İptal edilmiş bir rezervasyonda check-in yapılamaz.";
                return RedirectToAction("Index");
            }

            if (booking.IsCheckedIn)
            {
                TempData["BookingError"] = "Bu rezervasyon için zaten check-in yapılmış.";
                return RedirectToAction("Index");
            }



            booking.IsCheckedIn = true;
            booking.CheckInDate = DateTime.Now;

            if (booking.Room != null)
            {
                booking.Room.Status = RoomStatus.Occupied;
            }

            _myContext.SaveChanges();

            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Resepsiyon")]
        public IActionResult CheckOut(int id)
        {
            var booking = _myContext.Booking
                .Include(b => b.Room)
                .FirstOrDefault(b => b.Id == id);

            if (booking == null)
                return NotFound();

            if (booking.IsCancelled)
            {
                TempData["BookingError"] = "İptal edilmiş bir rezervasyonda check-out yapılamaz.";
                return RedirectToAction("Index");
            }

            if (!booking.IsCheckedIn)
            {
                TempData["BookingError"] = "Bu rezervasyon için henüz check-in yapılmamış.";
                return RedirectToAction("Index");
            }

            if (booking.IsCheckedOut)
            {
                TempData["BookingError"] = "Bu rezervasyon için zaten check-out yapılmış.";
                return RedirectToAction("Index");
            }

            booking.IsCheckedOut = true;
            booking.CheckOutDate = DateTime.Now;

            // Çıkış sonrası oda temizlik bekliyor
            if (booking.Room != null)
            {
                booking.Room.Status = RoomStatus.Dirty;
            }

            _myContext.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}
