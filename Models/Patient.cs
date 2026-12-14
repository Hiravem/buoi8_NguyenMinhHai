using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NguyenMinhHai.Models
{
    public class Patient
    {
        [Key]
        public int PatientId { get; set; }

        [Required(ErrorMessage = "Tên bệnh nhân không được để trống")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Tên bệnh nhân phải từ 2 đến 100 ký tự")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Số điện thoại không được để trống")]
        [StringLength(15, MinimumLength = 9, ErrorMessage = "Số điện thoại phải từ 9 đến 15 ký tự")]
        public string Phone { get; set; } = string.Empty;

        [Required(ErrorMessage = "Địa chỉ không được để trống")]
        [StringLength(200, MinimumLength = 3, ErrorMessage = "Địa chỉ phải từ 3 đến 200 ký tự")]
        public string Address { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng chọn bác sĩ phụ trách")]
        [ForeignKey("Doctor")]
        public int DoctorId { get; set; }

        public virtual Doctor? Doctor { get; set; }
    }
}
