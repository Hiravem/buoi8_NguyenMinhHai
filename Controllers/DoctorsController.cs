using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NguyenMinhHai.Data;
using NguyenMinhHai.Models;

namespace NguyenMinhHai.Controllers
{
    [Authorize]
    public class DoctorsController : Controller
    {
        // GET: Doctors
        public IActionResult Index(string? searchString)
        {
            ViewBag.SearchString = searchString;
            var doctors = HospitalRepository.GetDoctors(searchString);
            return View(doctors);
        }

        // GET: Doctors/Details/5
        public IActionResult Details(int id)
        {
            var doctor = HospitalRepository.GetDoctorById(id);
            if (doctor == null)
            {
                return NotFound();
            }
            return View(doctor);
        }

        // GET: Doctors/Create
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            return View(new Doctor());
        }

        // POST: Doctors/Create
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public IActionResult Create([Bind("Name,Specialty,Experience")] Doctor doctor)
        {
            if (ModelState.IsValid)
            {
                HospitalRepository.AddDoctor(doctor);
                TempData["SuccessMessage"] = $"Đã thêm bác sĩ \"{doctor.Name}\" thành công.";
                return RedirectToAction(nameof(Index));
            }
            return View(doctor);
        }

        // GET: Doctors/Edit/5
        [Authorize(Roles = "Admin")]
        public IActionResult Edit(int id)
        {
            var doctor = HospitalRepository.GetDoctorById(id);
            if (doctor == null)
            {
                return NotFound();
            }
            return View(doctor);
        }

        // POST: Doctors/Edit/5
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, [Bind("DoctorId,Name,Specialty,Experience")] Doctor doctor)
        {
            if (id != doctor.DoctorId)
            {
                return BadRequest();
            }

            if (ModelState.IsValid)
            {
                if (!HospitalRepository.UpdateDoctor(doctor))
                {
                    return NotFound();
                }
                TempData["SuccessMessage"] = $"Đã cập nhật thông tin bác sĩ \"{doctor.Name}\" thành công.";
                return RedirectToAction(nameof(Index));
            }
            return View(doctor);
        }

        // GET: Doctors/Delete/5
        [Authorize(Roles = "Admin")]
        public IActionResult Delete(int id)
        {
            var doctor = HospitalRepository.GetDoctorById(id);
            if (doctor == null)
            {
                return NotFound();
            }
            return View(doctor);
        }

        // POST: Doctors/Delete/5
        [HttpPost, ActionName("Delete")]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var doctor = HospitalRepository.GetDoctorById(id);
            if (doctor == null)
            {
                return NotFound();
            }

            HospitalRepository.DeleteDoctor(id);
            TempData["SuccessMessage"] = $"Đã xóa bác sĩ \"{doctor.Name}\" thành công.";
            return RedirectToAction(nameof(Index));
        }
    }
}
