using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Otel.Data;
using Otel.Data.Entities;

namespace Otel.Controllers
{

    public class GuestController : Controller
    {
        private readonly MyContext _myContext;

        public GuestController(MyContext context)
        {
            _myContext = context;
        }
        [Authorize(Roles = "Admin,Resepsiyon")]
        public IActionResult Index()
        {
            var guests = _myContext.Guest
              .OrderBy(g => g.Adi)
              .ThenBy(g => g.Soyadi)
              .ToList();

            return View(guests);
        }


        [HttpGet]
        [Authorize(Roles = "Admin,Resepsiyon")]
        public IActionResult AddGuest()
        {
            var model = new Guest();
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Resepsiyon")]
        public IActionResult AddGuest(Guest guest)
        {
            if (!ModelState.IsValid)
            {
                return View(guest);
            }

            // TC 11 hane kontrolü 
            if (!string.IsNullOrEmpty(guest.TC) &&
                (guest.TC.Length != 11 || !guest.TC.All(char.IsDigit)))
            {
                ModelState.AddModelError("TC", "TC 11 haneli sayısal olmalıdır.");
                return View(guest);
            }

            // TC'ye göre misafir var mı?
            var dbGuest = _myContext.Guest.FirstOrDefault(x => x.TC == guest.TC);

            if (dbGuest == null)
            {
                // YOKSA: yeni misafir
                _myContext.Guest.Add(guest);
            }
            else
            {
                // VARSA: misafir bilgilerini güncelle
                dbGuest.Adi = guest.Adi;
                dbGuest.Soyadi = guest.Soyadi;
                dbGuest.Telefon = guest.Telefon;
                dbGuest.Age = guest.Age;

                _myContext.Guest.Update(dbGuest);
            }

            _myContext.SaveChanges();

            return RedirectToAction(nameof(Index));
        }
        [HttpGet]
        [Authorize(Roles = "Admin,Resepsiyon")]
        public IActionResult GetGuestByTc(string tc)
        {
            if (string.IsNullOrWhiteSpace(tc) || tc.Length != 11)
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
        public IActionResult Edit(int id)
        {
            var guest = _myContext.Guest.Find(id);
            if (guest == null)
            {
                return NotFound();
            }

            return View(guest);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Resepsiyon")]
        public IActionResult Edit(int id, Guest guest)
        {
            if (id != guest.Id)
                return BadRequest();

            if (!ModelState.IsValid)
            {
                return View(guest);
            }

            // TC kontrolü
            if (!string.IsNullOrEmpty(guest.TC) &&
                (guest.TC.Length != 11 || !guest.TC.All(char.IsDigit)))
            {
                ModelState.AddModelError("TC", "TC 11 haneli sayısal olmalıdır.");
                return View(guest);
            }

            _myContext.Guest.Update(guest);
            _myContext.SaveChanges();

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        [Authorize(Roles = "Admin,Resepsiyon")]
        public IActionResult Details(int id)
        {
            var guest = _myContext.Guest
                .Include(g => g.BookingGuests)
                    .ThenInclude(bg => bg.Booking)
                .FirstOrDefault(g => g.Id == id);

            if (guest == null)
                return NotFound();

            return View(guest);
        }

        [HttpGet]
        [Authorize(Roles = "Admin,Resepsiyon")]
        public IActionResult Delete(int id)
        {
            var guest = _myContext.Guest.Find(id);
            if (guest == null)
            {
                return NotFound();
            }

            return View(guest);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Resepsiyon")]
        public IActionResult DeleteConfirmed(int id)
        {
            var guest = _myContext.Guest
                .Include(g => g.BookingGuests)
                .FirstOrDefault(g => g.Id == id);

            if (guest != null)
            {
                // Önce ilişkileri sil (BookingGuest), sonra Guest’i sil
                _myContext.BookingGuest.RemoveRange(guest.BookingGuests);
                _myContext.Guest.Remove(guest);
                _myContext.SaveChanges();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
