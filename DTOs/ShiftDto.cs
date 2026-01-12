namespace Misa.Fresher.ShiftManagementProject.DTOs
{
    // DTO trả về cho client
    public class ShiftDto
    {
        public int ShiftId { get; set; }
        public string ShiftCode { get; set; } = string.Empty;
        public string ShiftName { get; set; } = string.Empty;
        public string StartTime { get; set; } = string.Empty;      // Format: "07:00"
        public string EndTime { get; set; } = string.Empty;        // Format: "11:00"
        public string? BreakStartTime { get; set; }
        public string? BreakEndTime { get; set; }
        public double WorkingHours { get; set; }
        public double BreakHours { get; set; }
        public string? Description { get; set; }
        public int Status { get; set; }
        public string StatusText { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; }
    }
}