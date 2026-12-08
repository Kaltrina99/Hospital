using Hospital.Services;
using Hospital.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Hospital.Utilities;

namespace Hospital.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = WebSiteRoles.WebSite_Admin)]
    public class HospitalsController : Controller
    {
        private IHospitalInfo _hospitalInfo;

        public HospitalsController(IHospitalInfo hospitalInfo)
        {
            _hospitalInfo = hospitalInfo;
        }

        public IActionResult Index(int pageNumber=1,int pageSize=10)
        {
            return View(_hospitalInfo.GetAll(pageNumber,pageSize));
        }
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var viewModel=_hospitalInfo.GetHospitalById(id);
            if (viewModel == null)
            {
                return NotFound();
            }

            return View(viewModel);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(HospitalInfoViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            if (_hospitalInfo.GetHospitalById(vm.Id) == null)
            {
                return NotFound();
            }

            _hospitalInfo.UpdateHospitalInfo(vm);
            return RedirectToAction("Index");
        }
        [HttpGet]
        public IActionResult Create() 
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(HospitalInfoViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            _hospitalInfo.InsertHospitalInfo(vm);
            return RedirectToAction("Index");
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id) 
        {
            if (_hospitalInfo.GetHospitalById(id) == null)
            {
                return NotFound();
            }

            _hospitalInfo.DeleteHospitalInfo(id);
            return RedirectToAction("Index");
        }
        [HttpGet]
        public IActionResult Details(int id) 
        {
            var viewModel = _hospitalInfo.GetHospitalById(id);
            if (viewModel == null)
            {
                return NotFound();
            }

            return View(viewModel);
        }
    }
}
