using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Otel.Data;
using Otel.Data.Entities;

namespace Otel.Controllers
{
    [Authorize(Roles = "Admin")]
    public class RoomPricingController : Controller
    {
        private readonly MyContext _myContext;

        public RoomPricingController(MyContext myContext)
        {
              _myContext = myContext;  
        }

        public IActionResult Index()
        {
            var list = _myContext.RoomPricing.Include(x => x.Room).ToList();
            return View(list);
        }


        public IActionResult Edit(int id)
        {
            var pricing = _myContext.RoomPricing.FirstOrDefault(x => x.Id == id);
            if (pricing == null)
            {
                return NotFound();
            }
            ViewBag.RoomList = new SelectList(_myContext.Room.ToList(), "Id", "OdaNumarasi");
            return View(pricing);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(RoomPricing model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var pricing = _myContext.RoomPricing.FirstOrDefault(x => x.Id == model.Id);
            if (pricing == null)
            {
                return NotFound();
            }

            pricing.RoomId = model.RoomId;
            pricing.Title = model.Title;
            pricing.Age1 = model.Age1;
            pricing.Age2 = model.Age2;
            pricing.Pricing = model.Pricing;

            _myContext.Update(pricing);
            _myContext.SaveChanges();

            return RedirectToAction("Index");
        }


        public IActionResult Create()
        {
            ViewBag.RoomList = new SelectList(_myContext.Room.ToList(), "Id", "OdaNumarasi");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(RoomPricing model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.RoomList = new SelectList(_myContext.Room.ToList(), "Id", "OdaNumarasi");
                return View(model);
            }

            _myContext.RoomPricing.Add(model);
            _myContext.SaveChanges();
            return RedirectToAction("Index");
        }
      
        public IActionResult Delete(int id)
        {
            var pricing = _myContext.RoomPricing
                .Include(x => x.Room)
                .FirstOrDefault(x => x.Id == id);

            if (pricing == null)
            {
                return NotFound();
            }

            return View(pricing);
        }

      
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var pricing = _myContext.RoomPricing.FirstOrDefault(x => x.Id == id);
            if (pricing == null)
            {
                return NotFound();
            }

            _myContext.RoomPricing.Remove(pricing);
            _myContext.SaveChanges();

            return RedirectToAction("Index");
        }


    }
}
