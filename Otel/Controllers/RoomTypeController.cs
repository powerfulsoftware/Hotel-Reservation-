using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Otel.Data;
using Otel.Data.Entities;

namespace Otel.Controllers
{
    [Authorize(Roles = "Admin")]
    public class RoomTypeController : Controller
    {
        private readonly MyContext _myContext;
        public RoomTypeController(MyContext myContext)
        {
            _myContext = myContext;
        }
        public IActionResult Index()
        {
            var list = _myContext.RoomType.ToList();    

            return View(list);
        }
        [HttpGet]
        public IActionResult Create()
        {
            RoomType model = new RoomType();
            return View(model);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(RoomType model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            _myContext.Add(model);
            _myContext.SaveChanges();

            return RedirectToAction("Index");

        }
        public IActionResult Edit(int Id)
        {
            var roomType = _myContext.RoomType.Where(x => x.Id == Id).FirstOrDefault();

            return View(roomType);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(RoomType model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var roomType = _myContext.RoomType.FirstOrDefault(x => x.Id == model.Id);

            if (roomType == null)
            {
                return NotFound();
            }


            roomType.Adi = model.Adi;
       

            _myContext.Update(roomType);
            _myContext.SaveChanges();

            return RedirectToAction("Index");

        }
        public IActionResult Delete(int id)
        {
            var roomType = _myContext.RoomType.FirstOrDefault(x => x.Id == id);
            if (roomType == null)
            {
                return NotFound();
            }

            return View(roomType);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var roomType = _myContext.RoomType.FirstOrDefault(x => x.Id == id);
            if (roomType == null)
            {
                return NotFound();
            }

            _myContext.RoomType.Remove(roomType);
            _myContext.SaveChanges();

            return RedirectToAction("Index");
        }



    }
}
