using NguyenMinhHai.Models;

namespace NguyenMinhHai.Data
{
    /// <summary>
    /// Kho dữ liệu mẫu trong bộ nhớ sử dụng List&lt;T&gt; (không dùng SQL).
    /// </summary>
    public static class HospitalRepository
    {
        private static readonly object _lock = new();

        public static List<Doctor> Doctors { get; } = new List<Doctor>
        {
            new Doctor
            {
                DoctorId = 1,
                Name = "BS. Nguyễn Văn An",
                Specialty = "Tim mạch",
                Experience = 12
            },
            new Doctor
            {
                DoctorId = 2,
                Name = "BS. Trần Thị Bình",
                Specialty = "Nhi khoa",
                Experience = 8
            },
            new Doctor
            {
                DoctorId = 3,
                Name = "BS. Lê Hoàng Cường",
                Specialty = "Ngoại tổng quát",
                Experience = 15
            },
            
        };

        public static List<Patient> Patients { get; } = new List<Patient>
        {
            new Patient
            { 
                PatientId = 1,
                Name = "Nguyễn Minh Hải",
                Phone = "0912345678",
                Address = "TP. Thái Nguyên",
                DoctorId = 1
            },
            new Patient
            {
                PatientId = 2,
                Name = "Hoàng Thị Lan",
                Phone = "0987654321",
                Address = "Quận Cầu Giấy, Hà Nội",
                DoctorId = 1
            },
            new Patient
            {
                PatientId = 3,
                Name = "Trần Đức Minh",
                Phone = "0905123456",
                Address = "TP. Sông Công, Thái Nguyên",
                DoctorId = 2
            },
            new Patient
            {
                PatientId = 4,
                Name = "Lê Ngọc Ánh",
                Phone = "0936987654",
                Address = "TP. Phổ Yên, Thái Nguyên",
                DoctorId = 2
            },
            new Patient
            {
                PatientId = 5,
                Name = "Phạm Văn Tuấn",
                Phone = "0978112233",
                Address = "Huyện Phú Bình, Thái Nguyên",
                DoctorId = 3
            },
            
            new Patient
            {
                PatientId = 8,
                Name = "Ngô Thị Mai",
                Phone = "0918778899",
                Address = "Quận Đống Đa, Hà Nội",
                DoctorId = 3
            }
        };

        static HospitalRepository()
        {
            SyncNavigationProperties();
        }

        /// <summary>
        /// Đồng bộ thuộc tính điều hướng giữa Doctor.Patients và Patient.Doctor trong List.
        /// </summary>
        public static void SyncNavigationProperties()
        {
            lock (_lock)
            {
                foreach (var doctor in Doctors)
                {
                    doctor.Patients = Patients
                        .Where(p => p.DoctorId == doctor.DoctorId)
                        .ToList();
                }

                foreach (var patient in Patients)
                {
                    patient.Doctor = Doctors.FirstOrDefault(d => d.DoctorId == patient.DoctorId);
                }
            }
        }

        public static List<Doctor> GetDoctors(string? searchName = null)
        {
            lock (_lock)
            {
                SyncNavigationProperties();
                IEnumerable<Doctor> query = Doctors;
                if (!string.IsNullOrWhiteSpace(searchName))
                {
                    string keyword = searchName.Trim();
                    query = query.Where(d => d.Name.Contains(keyword, StringComparison.OrdinalIgnoreCase));
                }
                return query.OrderBy(d => d.DoctorId).ToList();
            }
        }

        public static Doctor? GetDoctorById(int id)
        {
            lock (_lock)
            {
                SyncNavigationProperties();
                return Doctors.FirstOrDefault(d => d.DoctorId == id);
            }
        }

        public static void AddDoctor(Doctor doctor)
        {
            lock (_lock)
            {
                doctor.DoctorId = Doctors.Count > 0 ? Doctors.Max(d => d.DoctorId) + 1 : 1;
                doctor.Patients = new List<Patient>();
                Doctors.Add(doctor);
                SyncNavigationProperties();
            }
        }

        public static bool UpdateDoctor(Doctor updatedDoctor)
        {
            lock (_lock)
            {
                var existing = Doctors.FirstOrDefault(d => d.DoctorId == updatedDoctor.DoctorId);
                if (existing == null) return false;

                existing.Name = updatedDoctor.Name;
                existing.Specialty = updatedDoctor.Specialty;
                existing.Experience = updatedDoctor.Experience;
                SyncNavigationProperties();
                return true;
            }
        }

        public static bool DeleteDoctor(int id)
        {
            lock (_lock)
            {
                var existing = Doctors.FirstOrDefault(d => d.DoctorId == id);
                if (existing == null) return false;

                // Xóa các bệnh nhân thuộc bác sĩ này để đảm bảo toàn vẹn khóa ngoại trong List
                Patients.RemoveAll(p => p.DoctorId == id);
                Doctors.Remove(existing);
                SyncNavigationProperties();
                return true;
            }
        }

        public static List<Patient> GetPatients(string? searchName = null, int? doctorId = null)
        {
            lock (_lock)
            {
                SyncNavigationProperties();
                IEnumerable<Patient> query = Patients;

                if (!string.IsNullOrWhiteSpace(searchName))
                {
                    string keyword = searchName.Trim();
                    query = query.Where(p => p.Name.Contains(keyword, StringComparison.OrdinalIgnoreCase));
                }

                if (doctorId.HasValue && doctorId.Value > 0)
                {
                    query = query.Where(p => p.DoctorId == doctorId.Value);
                }

                return query.OrderBy(p => p.PatientId).ToList();
            }
        }

        public static Patient? GetPatientById(int id)
        {
            lock (_lock)
            {
                SyncNavigationProperties();
                return Patients.FirstOrDefault(p => p.PatientId == id);
            }
        }

        public static void AddPatient(Patient patient)
        {
            lock (_lock)
            {
                patient.PatientId = Patients.Count > 0 ? Patients.Max(p => p.PatientId) + 1 : 1;
                Patients.Add(patient);
                SyncNavigationProperties();
            }
        }

        public static bool UpdatePatient(Patient updatedPatient)
        {
            lock (_lock)
            {
                var existing = Patients.FirstOrDefault(p => p.PatientId == updatedPatient.PatientId);
                if (existing == null) return false;

                existing.Name = updatedPatient.Name;
                existing.Phone = updatedPatient.Phone;
                existing.Address = updatedPatient.Address;
                existing.DoctorId = updatedPatient.DoctorId;
                SyncNavigationProperties();
                return true;
            }
        }

        public static bool DeletePatient(int id)
        {
            lock (_lock)
            {
                var existing = Patients.FirstOrDefault(p => p.PatientId == id);
                if (existing == null) return false;

                Patients.Remove(existing);
                SyncNavigationProperties();
                return true;
            }
        }

        public static DoctorPatientViewModel GetCombinedViewModel(string? searchKeyword = null, int? doctorId = null)
        {
            lock (_lock)
            {
                SyncNavigationProperties();

                IEnumerable<Patient> filteredPatients = Patients;
                if (doctorId.HasValue && doctorId.Value > 0)
                {
                    filteredPatients = filteredPatients.Where(p => p.DoctorId == doctorId.Value);
                }

                if (!string.IsNullOrWhiteSpace(searchKeyword))
                {
                    string keyword = searchKeyword.Trim();
                    filteredPatients = filteredPatients.Where(p =>
                        p.Name.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                        (p.Doctor != null && p.Doctor.Name.Contains(keyword, StringComparison.OrdinalIgnoreCase)));
                }

                var records = filteredPatients
                    .OrderBy(p => p.PatientId)
                    .Select(p => new DoctorPatientRecordViewModel
                    {
                        PatientId = p.PatientId,
                        PatientName = p.Name,
                        Phone = p.Phone,
                        Address = p.Address,
                        DoctorId = p.DoctorId,
                        DoctorName = p.Doctor?.Name ?? "Chưa phân công",
                        Specialty = p.Doctor?.Specialty ?? "-",
                        Experience = p.Doctor?.Experience ?? 0
                    })
                    .ToList();

                return new DoctorPatientViewModel
                {
                    SearchKeyword = searchKeyword,
                    SelectedDoctorId = doctorId,
                    TotalDoctors = Doctors.Count,
                    TotalPatients = Patients.Count,
                    AverageExperience = Doctors.Count > 0 ? Math.Round(Doctors.Average(d => d.Experience), 1) : 0,
                    Doctors = Doctors.OrderBy(d => d.DoctorId).ToList(),
                    Patients = Patients.OrderBy(p => p.PatientId).ToList(),
                    Records = records
                };
            }
        }
    }
}
