using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Otel.BusinessLayer.Repositories;
using Otel.Data;
using Otel.Data.Entities;
using System.Threading.Tasks;

namespace Otel.Controllers
{
    [Authorize(Roles = "Admin")]
    public class RoomController : Controller
    {
        private readonly IRoomRepository _roomRepository;
        private readonly MyContext _myContext;
        public RoomController(MyContext myContext, IRoomRepository roomRepository)
        {
               _myContext = myContext;
               _roomRepository = roomRepository;

        }

        public async Task<IActionResult> Index()
        {

            var model1 = await _roomRepository.GetAllRoomAsync();


            var model = _myContext.Room.ToList();
            

            return View(model);
        }
        public IActionResult Create()
        {
            ViewBag.RoomTypeList = new SelectList(_myContext.RoomType.ToList(), "Id", "Adi");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Room model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.RoomTypeList = new SelectList(_myContext.RoomType.ToList(), "Id", "Adi");
                return View(model);
            }

            _myContext.Room.Add(model);
            _myContext.SaveChanges();

            return RedirectToAction("Index");
        }

        public IActionResult Edit(int id)
        {
            var room = _myContext.Room.FirstOrDefault(x => x.Id == id);
            if (room == null)
                return NotFound();

            ViewBag.RoomTypeList = new SelectList(_myContext.RoomType.ToList(), "Id", "Adi", room.RoomTypeId);
            return View(room);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Room model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.RoomTypeList = new SelectList(_myContext.RoomType.ToList(), "Id", "Adi", model.RoomTypeId);
                return View(model);
            }

            var room = _myContext.Room.FirstOrDefault(x => x.Id == model.Id);
            if (room == null)
                return NotFound();

            room.OdaNumarasi = model.OdaNumarasi;
            room.RoomTypeId = model.RoomTypeId;

            _myContext.Room.Update(room);
            _myContext.SaveChanges();

            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            var room = _myContext.Room
                .Include(x => x.RoomType)
                .FirstOrDefault(x => x.Id == id);

            if (room == null)
                return NotFound();

            return View(room);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var room = _myContext.Room.FirstOrDefault(x => x.Id == id);
            if (room == null)
                return NotFound();

            _myContext.Room.Remove(room);
            _myContext.SaveChanges();

            return RedirectToAction("Index");
        }


    }
}
