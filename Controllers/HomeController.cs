using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using NguyenMinhHai.Data;
using NguyenMinhHai.Models;

namespace NguyenMinhHai.Controllers
{
    public class HomeController : Controller
    {
        [Authorize]
        public IActionResult Index(string? searchString, int? doctorId)
        {
            var model = HospitalRepository.GetCombinedViewModel(searchString, doctorId);
            ViewBag.Doctors = new SelectList(model.Doctors, "DoctorId", "Name", doctorId);
            return View(model);
        }

        [AllowAnonymous]
        public IActionResult Privacy()
        {
            return View();
        }

        [AllowAnonymous]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
