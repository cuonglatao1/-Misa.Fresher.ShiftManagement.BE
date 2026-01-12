using System.ComponentModel.DataAnnotations;

namespace Misa.Fresher.ShiftManagementProject.DTOs
{
    // DTO để tạo ca mới
    public class ShiftCreateDto
    {
        [Required(ErrorMessage = "Mã ca không được để trống")]
        [StringLength(20, ErrorMessage = "Mã ca không được vượt quá 20 ký tự")]
        public string ShiftCode { get; set; } = string.Empty;

        [Required(ErrorMessage = "Tên ca không được để trống")]
        [StringLength(50, ErrorMessage = "Tên ca không được vượt quá 50 ký tự")]
        public string ShiftName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Giờ vào ca không được để trống")]
        public string StartTime { get; set; } = string.Empty;  // Format: "07:00"

        [Required(ErrorMessage = "Giờ hết ca không được để trống")]
        public string EndTime { get; set; } = string.Empty;

        public string? BreakStartTime { get; set; }
        public string? BreakEndTime { get; set; }
        public string? Description { get; set; }
        public int Status { get; set; } = 1;
    }
}