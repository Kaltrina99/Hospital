using Microsoft.AspNetCore.Mvc;
using Hospital.ViewModels;
using Hospital.Services;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Authorization;
using Hospital.Utilities;

namespace Contact.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = WebSiteRoles.WebSite_Admin)]
    public class ContactsController : Controller
    {
        private IContactService _contact;
        private IHospitalInfo _hospitalInfo;

        public ContactsController(IContactService contact, IHospitalInfo hospitalInfo)
        {
            _contact = contact;
            _hospitalInfo= hospitalInfo;
        }

        public IActionResult Index(int pageNumber=1,int pageSize=10)
        {
            return View(_contact.GetAll(pageNumber,pageSize));
        }
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var viewModel=_contact.GetContactById(id);
            if (viewModel == null)
            {
                return NotFound();
            }

            ViewBag.hospital = new SelectList(_hospitalInfo.GetAll(), "Id", "Name");
            return View(viewModel);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(ContactViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.hospital = new SelectList(_hospitalInfo.GetAll(), "Id", "Name", vm.HospitalId);
                return View(vm);
            }

            if (_contact.GetContactById(vm.Id) == null)
            {
                return NotFound();
            }

            _contact.UpdateContact(vm);
            return RedirectToAction("Index");
        }
        [HttpGet]
        public IActionResult Create() 
        {
            ViewBag.hospital = new SelectList(_hospitalInfo.GetAll(), "Id", "Name");
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(ContactViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.hospital = new SelectList(_hospitalInfo.GetAll(), "Id", "Name", vm.HospitalId);
                return View(vm);
            }

            _contact.InsertContact(vm);
            return RedirectToAction("Index");
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id) 
        {
            if (_contact.GetContactById(id) == null)
            {
                return NotFound();
            }

            _contact.DeleteContact(id);
            return RedirectToAction("Index");
        }
        [HttpGet]
        public IActionResult Details(int id) 
        {
            var viewModel = _contact.GetContactById(id);
            if (viewModel == null)
            {
                return NotFound();
            }

            return View(viewModel);
        }
    }
}
