using Microsoft.AspNetCore.Mvc;
using Hospital.ViewModels;
using Hospital.Services;
using Microsoft.AspNetCore.Authorization;
using Hospital.Utilities;

namespace Room.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = WebSiteRoles.WebSite_Admin)]
    public class RoomsController : Controller
    {
        private IRoomService _Room;

        public RoomsController(IRoomService Room)
        {
            _Room = Room;
        }

        public IActionResult Index(int pageNumber=1,int pageSize=10)
        {
            return View(_Room.GetAll(pageNumber,pageSize));
        }
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var viewModel=_Room.GetRoomById(id);
            if (viewModel == null)
            {
                return NotFound();
            }

            return View(viewModel);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(RoomViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            if (_Room.GetRoomById(vm.Id) == null)
            {
                return NotFound();
            }

            _Room.UpdateRoom(vm);
            return RedirectToAction("Index");
        }
        [HttpGet]
        public IActionResult Create() 
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(RoomViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            _Room.InsertRoom(vm);
            return RedirectToAction("Index");
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id) 
        {
            if (_Room.GetRoomById(id) == null)
            {
                return NotFound();
            }

            _Room.DeleteRoom(id);
            return RedirectToAction("Index");
        }
        [HttpGet]
        public IActionResult Details(int id) 
        {
            var viewModel = _Room.GetRoomById(id);
            if (viewModel == null)
            {
                return NotFound();
            }

            return View(viewModel);
        }
    }
}
