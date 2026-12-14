using System.ComponentModel.DataAnnotations;

namespace NguyenMinhHai.Models
{
   
    public class DoctorPatientViewModel
    {
        public string? SearchKeyword { get; set; }

        public int? SelectedDoctorId { get; set; }

        public int TotalDoctors { get; set; }
        public int TotalPatients { get; set; }
        public double AverageExperience { get; set; }

        public List<Doctor> Doctors { get; set; } = new List<Doctor>();
        public List<Patient> Patients { get; set; } = new List<Patient>();
        public List<DoctorPatientRecordViewModel> Records { get; set; } = new List<DoctorPatientRecordViewModel>();
    }

  
    public class DoctorPatientRecordViewModel
    {
        public int PatientId { get; set; }

        public string PatientName { get; set; } = string.Empty;

        public string Phone { get; set; } = string.Empty;

        public string Address { get; set; } = string.Empty;

        public int DoctorId { get; set; }

        public string DoctorName { get; set; } = string.Empty;

        public string Specialty { get; set; } = string.Empty;

        public int Experience { get; set; }
    }
}
