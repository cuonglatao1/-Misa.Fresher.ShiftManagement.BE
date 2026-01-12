using System.ComponentModel.DataAnnotations;

namespace Misa.Fresher.ShiftManagementProject.DTOs
{
    // DTO để cập nhật ca
    public class ShiftUpdateDto
    {
        [Required(ErrorMessage = "Mã ca không được để trống")]
        [StringLength(20)]
        public string ShiftCode { get; set; } = string.Empty;

        [Required(ErrorMessage = "Tên ca không được để trống")]
        [StringLength(50)]
        public string ShiftName { get; set; } = string.Empty;

        [Required]
        public string StartTime { get; set; } = string.Empty;

        [Required]
        public string EndTime { get; set; } = string.Empty;

        public string? BreakStartTime { get; set; }
        public string? BreakEndTime { get; set; }
        public string? Description { get; set; }
        public int Status { get; set; }
    }
}