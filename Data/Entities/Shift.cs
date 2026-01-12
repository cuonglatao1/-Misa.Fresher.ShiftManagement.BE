using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Misa.Fresher.ShiftManagementProject.Data.Entities
{
    /// <summary>
    /// Entity đại diện cho 1 ca làm việc trong database
    /// </summary>
    [Table("Shifts")]
    public class Shift
    {
        // ID ca làm việc - Primary Key, tự động tăng
        [Key]
        [Column("ShiftId")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ShiftId { get; set; }

        // Mã ca - Bắt buộc, Unique, Max 20 ký tự (VD: "CA1", "HC1")
        [Required(ErrorMessage = "Mã ca không được để trống")]
        [StringLength(20, ErrorMessage = "Mã ca không được vượt quá 20 ký tự")]
        [Column("ShiftCode")]
        public string ShiftCode { get; set; } = string.Empty;

        // Tên ca - Bắt buộc, Max 50 ký tự (VD: "Ca sáng", "Ca chiều")
        [Required(ErrorMessage = "Tên ca không được để trống")]
        [StringLength(50, ErrorMessage = "Tên ca không được vượt quá 50 ký tự")]
        [Column("ShiftName")]
        public string ShiftName { get; set; } = string.Empty;

        // Giờ vào ca - Bắt buộc (VD: 07:00:00)
        [Required(ErrorMessage = "Giờ vào ca không được để trống")]
        [Column("StartTime")]
        public TimeSpan StartTime { get; set; }

        // Giờ hết ca - Bắt buộc (VD: 11:00:00)
        [Required(ErrorMessage = "Giờ hết ca không được để trống")]
        [Column("EndTime")]
        public TimeSpan EndTime { get; set; }

        // Giờ bắt đầu nghỉ - Không bắt buộc (VD: 09:00:00)
        [Column("BreakStartTime")]
        public TimeSpan? BreakStartTime { get; set; }

        // Giờ kết thúc nghỉ - Không bắt buộc (VD: 09:15:00)
        [Column("BreakEndTime")]
        public TimeSpan? BreakEndTime { get; set; }

        // Mô tả ca làm việc - Không bắt buộc
        [Column("Description")]
        public string? Description { get; set; }

        // Trạng thái: 0 = Ngừng sử dụng, 1 = Đang sử dụng
        [Column("Status")]
        public int Status { get; set; } = 1;

        // Ngày tạo - Tự động lấy thời gian hiện tại
        [Column("CreatedDate")]
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        // Người tạo
        [Column("CreatedBy")]
        [StringLength(50)]
        public string? CreatedBy { get; set; }

        // Ngày sửa lần cuối
        [Column("ModifiedDate")]
        public DateTime? ModifiedDate { get; set; }

        // Người sửa lần cuối
        [Column("ModifiedBy")]
        [StringLength(50)]
        public string? ModifiedBy { get; set; }

        // Số giờ làm việc thực tế (đã trừ giờ nghỉ) - Tự động tính, không lưu DB
        [NotMapped]
        public double WorkingHours
        {
            get
            {
                var totalHours = (EndTime - StartTime).TotalHours;
                var breakHours = BreakHours;
                return Math.Round(totalHours - breakHours, 2);
            }
        }

        // Số giờ nghỉ giữa ca - Tự động tính, không lưu DB
        [NotMapped]
        public double BreakHours
        {
            get
            {
                if (BreakStartTime.HasValue && BreakEndTime.HasValue)
                {
                    return Math.Round((BreakEndTime.Value - BreakStartTime.Value).TotalHours, 2);
                }
                return 0;
            }
        }

        // Trạng thái dạng text - Tự động tính, không lưu DB
        [NotMapped]
        public string StatusText => Status == 1 ? "Đang sử dụng" : "Ngừng sử dụng";
    }
}