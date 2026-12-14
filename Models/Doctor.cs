using System.ComponentModel.DataAnnotations;

namespace NguyenMinhHai.Models
{
    public class Doctor
    {
        [Key]
        public int DoctorId { get; set; }

        [Required(ErrorMessage = "Tên bác sĩ không được để trống")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Tên bác sĩ phải từ 2 đến 100 ký tự")]
        
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Chuyên khoa không được để trống")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Chuyên khoa phải từ 2 đến 100 ký tự")]
        
        public string Specialty { get; set; } = string.Empty;

        [Required(ErrorMessage = "Số năm kinh nghiệm không được để trống")]
        [Range(0, 60, ErrorMessage = "Kinh nghiệm phải nằm trong khoảng từ 0 đến 60 năm")]
        
        public int Experience { get; set; }

        
        public virtual ICollection<Patient> Patients { get; set; } = new List<Patient>();
    }
}
