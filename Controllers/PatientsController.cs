using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using NguyenMinhHai.Data;
using NguyenMinhHai.Models;

namespace NguyenMinhHai.Controllers
{
    [Authorize]
    public class PatientsController : Controller
    {
        private void PopulateDoctorsDropDown(int? selectedDoctorId = null)
        {
            var doctors = HospitalRepository.GetDoctors();
            ViewBag.Doctors = new SelectList(doctors, "DoctorId", "Name", selectedDoctorId);
        }

        // GET: Patients
        public IActionResult Index(string? searchString, int? doctorId)
        {
            ViewBag.SearchString = searchString;
            ViewBag.SelectedDoctorId = doctorId;
            PopulateDoctorsDropDown(doctorId);

            var patients = HospitalRepository.GetPatients(searchString, doctorId);
            return View(patients);
        }

        // GET: Patients/Details/5
        public IActionResult Details(int id)
        {
            var patient = HospitalRepository.GetPatientById(id);
            if (patient == null)
            {
                return NotFound();
            }
            return View(patient);
        }

        // GET: Patients/Create
        [Authorize(Roles = "Admin")]
        public IActionResult Create(int? doctorId)
        {
            PopulateDoctorsDropDown(doctorId);
            var patient = new Patient();
            if (doctorId.HasValue)
            {
                patient.DoctorId = doctorId.Value;
            }
            return View(patient);
        }

        // POST: Patients/Create
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public IActionResult Create([Bind("Name,Phone,Address,DoctorId")] Patient patient)
        {
            if (HospitalRepository.GetDoctorById(patient.DoctorId) == null)
            {
                ModelState.AddModelError(nameof(Patient.DoctorId), "Bác sĩ được chọn không tồn tại.");
            }

            if (ModelState.IsValid)
            {
                HospitalRepository.AddPatient(patient);
                TempData["SuccessMessage"] = $"Đã thêm bệnh nhân \"{patient.Name}\" thành công.";
                return RedirectToAction(nameof(Index));
            }

            PopulateDoctorsDropDown(patient.DoctorId);
            return View(patient);
        }

        // GET: Patients/Edit/5
        [Authorize(Roles = "Admin")]
        public IActionResult Edit(int id)
        {
            var patient = HospitalRepository.GetPatientById(id);
            if (patient == null)
            {
                return NotFound();
            }
            PopulateDoctorsDropDown(patient.DoctorId);
            return View(patient);
        }

        // POST: Patients/Edit/5
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, [Bind("PatientId,Name,Phone,Address,DoctorId")] Patient patient)
        {
            if (id != patient.PatientId)
            {
                return BadRequest();
            }

            if (HospitalRepository.GetDoctorById(patient.DoctorId) == null)
            {
                ModelState.AddModelError(nameof(Patient.DoctorId), "Bác sĩ được chọn không tồn tại.");
            }

            if (ModelState.IsValid)
            {
                if (!HospitalRepository.UpdatePatient(patient))
                {
                    return NotFound();
                }
                TempData["SuccessMessage"] = $"Đã cập nhật thông tin bệnh nhân \"{patient.Name}\" thành công.";
                return RedirectToAction(nameof(Index));
            }

            PopulateDoctorsDropDown(patient.DoctorId);
            return View(patient);
        }

        // GET: Patients/Delete/5
        [Authorize(Roles = "Admin")]
        public IActionResult Delete(int id)
        {
            var patient = HospitalRepository.GetPatientById(id);
            if (patient == null)
            {
                return NotFound();
            }
            return View(patient);
        }

        // POST: Patients/Delete/5
        [HttpPost, ActionName("Delete")]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var patient = HospitalRepository.GetPatientById(id);
            if (patient == null)
            {
                return NotFound();
            }

            HospitalRepository.DeletePatient(id);
            TempData["SuccessMessage"] = $"Đã xóa bệnh nhân \"{patient.Name}\" thành công.";
            return RedirectToAction(nameof(Index));
        }
    }
}
