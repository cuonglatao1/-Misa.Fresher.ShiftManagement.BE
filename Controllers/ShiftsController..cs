using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Misa.Fresher.ShiftManagementProject.Data;
using Misa.Fresher.ShiftManagementProject.Data.Entities;
using Misa.Fresher.ShiftManagementProject.DTOs;

namespace Misa.Fresher.ShiftManagementProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ShiftsController : ControllerBase
    {
        private readonly ShiftDbContext _context;

        public ShiftsController(ShiftDbContext context)
        {
            _context = context;
        }

        // GET: api/shifts?page=1&pageSize=10&search=ca&status=1
        [HttpGet]
        public async Task<IActionResult> GetShifts(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string? search = null,
            [FromQuery] int? status = null)
        {
            // Query cơ bản
            var query = _context.Shifts.AsQueryable();

            // Filter theo search
            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(s =>
                    s.ShiftCode.Contains(search) ||
                    s.ShiftName.Contains(search));
            }

            // Filter theo status
            if (status.HasValue)
            {
                query = query.Where(s => s.Status == status.Value);
            }

            // Tổng số records
            var totalRecords = await query.CountAsync();

            // Phân trang
            var shifts = await query
                .OrderByDescending(s => s.CreatedDate)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(s => new ShiftDto
                {
                    ShiftId = s.ShiftId,
                    ShiftCode = s.ShiftCode,
                    ShiftName = s.ShiftName,
                    StartTime = s.StartTime.ToString(@"hh\:mm"),
                    EndTime = s.EndTime.ToString(@"hh\:mm"),
                    BreakStartTime = s.BreakStartTime.HasValue ? s.BreakStartTime.Value.ToString(@"hh\:mm") : null,
                    BreakEndTime = s.BreakEndTime.HasValue ? s.BreakEndTime.Value.ToString(@"hh\:mm") : null,
                    WorkingHours = s.WorkingHours,
                    BreakHours = s.BreakHours,
                    Description = s.Description,
                    Status = s.Status,
                    StatusText = s.StatusText,
                    CreatedDate = s.CreatedDate
                })
                .ToListAsync();

            // Tính tổng số trang
            var totalPages = (int)Math.Ceiling(totalRecords / (double)pageSize);

            // Trả về kết quả
            var result = new PagedResultDto<ShiftDto>
            {
                Data = shifts,
                TotalRecords = totalRecords,
                CurrentPage = page,
                PageSize = pageSize,
                TotalPages = totalPages
            };

            return Ok(result);
        }

        // GET: api/shifts/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetShift(int id)
        {
            var shift = await _context.Shifts.FindAsync(id);

            if (shift == null)
                return NotFound(new { Message = "Không tìm thấy ca làm việc" });

            var shiftDto = new ShiftDto
            {
                ShiftId = shift.ShiftId,
                ShiftCode = shift.ShiftCode,
                ShiftName = shift.ShiftName,
                StartTime = shift.StartTime.ToString(@"hh\:mm"),
                EndTime = shift.EndTime.ToString(@"hh\:mm"),
                BreakStartTime = shift.BreakStartTime?.ToString(@"hh\:mm"),
                BreakEndTime = shift.BreakEndTime?.ToString(@"hh\:mm"),
                WorkingHours = shift.WorkingHours,
                BreakHours = shift.BreakHours,
                Description = shift.Description,
                Status = shift.Status,
                StatusText = shift.StatusText,
                CreatedDate = shift.CreatedDate
            };

            return Ok(shiftDto);
        }

        // POST: api/shifts
        [HttpPost]
        public async Task<IActionResult> CreateShift([FromBody] ShiftCreateDto dto)
        {
            // Kiểm tra mã ca đã tồn tại chưa
            var exists = await _context.Shifts.AnyAsync(s => s.ShiftCode == dto.ShiftCode);
            if (exists)
                return BadRequest(new { Message = "Mã ca đã tồn tại" });

            // Parse time strings - Tự động thêm ":00" nếu thiếu
            var startTimeStr = dto.StartTime.Split(':').Length == 2 ? dto.StartTime + ":00" : dto.StartTime;
            var endTimeStr = dto.EndTime.Split(':').Length == 2 ? dto.EndTime + ":00" : dto.EndTime;

            if (!TimeSpan.TryParse(startTimeStr, out var startTime))
                return BadRequest(new { Message = "Giờ vào ca không hợp lệ" });

            if (!TimeSpan.TryParse(endTimeStr, out var endTime))
                return BadRequest(new { Message = "Giờ hết ca không hợp lệ" });

            TimeSpan? breakStart = null;
            TimeSpan? breakEnd = null;

            if (!string.IsNullOrEmpty(dto.BreakStartTime))
            {
                var breakStartStr = dto.BreakStartTime.Split(':').Length == 2 ? dto.BreakStartTime + ":00" : dto.BreakStartTime;
                if (TimeSpan.TryParse(breakStartStr, out var bs))
                    breakStart = bs;
            }

            if (!string.IsNullOrEmpty(dto.BreakEndTime))
            {
                var breakEndStr = dto.BreakEndTime.Split(':').Length == 2 ? dto.BreakEndTime + ":00" : dto.BreakEndTime;
                if (TimeSpan.TryParse(breakEndStr, out var be))
                    breakEnd = be;
            }
            // Tạo entity
            var shift = new Shift
            {
                ShiftCode = dto.ShiftCode,
                ShiftName = dto.ShiftName,
                StartTime = startTime,
                EndTime = endTime,
                BreakStartTime = breakStart,
                BreakEndTime = breakEnd,
                Description = dto.Description,
                Status = dto.Status,
                CreatedBy = "SYSTEM",
                CreatedDate = DateTime.UtcNow
            };

            _context.Shifts.Add(shift);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetShift), new { id = shift.ShiftId }, shift);
        }

        // PUT: api/shifts/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateShift(int id, [FromBody] ShiftUpdateDto dto)
        {
            var shift = await _context.Shifts.FindAsync(id);
            if (shift == null)
                return NotFound(new { Message = "Không tìm thấy ca làm việc" });

            // Kiểm tra mã ca trùng (ngoại trừ chính nó)
            var exists = await _context.Shifts.AnyAsync(s => s.ShiftCode == dto.ShiftCode && s.ShiftId != id);
            if (exists)
                return BadRequest(new { Message = "Mã ca đã tồn tại" });

            // Parse time
            if (!TimeSpan.TryParse(dto.StartTime, out var startTime))
                return BadRequest(new { Message = "Giờ vào ca không hợp lệ" });

            if (!TimeSpan.TryParse(dto.EndTime, out var endTime))
                return BadRequest(new { Message = "Giờ hết ca không hợp lệ" });

            TimeSpan? breakStart = null;
            TimeSpan? breakEnd = null;

            if (!string.IsNullOrEmpty(dto.BreakStartTime) && TimeSpan.TryParse(dto.BreakStartTime, out var bs))
                breakStart = bs;

            if (!string.IsNullOrEmpty(dto.BreakEndTime) && TimeSpan.TryParse(dto.BreakEndTime, out var be))
                breakEnd = be;

            // Update
            shift.ShiftCode = dto.ShiftCode;
            shift.ShiftName = dto.ShiftName;
            shift.StartTime = startTime;
            shift.EndTime = endTime;
            shift.BreakStartTime = breakStart;
            shift.BreakEndTime = breakEnd;
            shift.Description = dto.Description;
            shift.Status = dto.Status;
            shift.ModifiedBy = "SYSTEM";
            shift.ModifiedDate = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return Ok(new { Message = "Cập nhật thành công", Data = shift });
        }

        // DELETE: api/shifts/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteShift(int id)
        {
            var shift = await _context.Shifts.FindAsync(id);
            if (shift == null)
                return NotFound(new { Message = "Không tìm thấy ca làm việc" });

            _context.Shifts.Remove(shift);
            await _context.SaveChangesAsync();

            return Ok(new { Message = "Xóa thành công" });
        }

        // PATCH: api/shifts/batch-status
        [HttpPatch("batch-status")]
        public async Task<IActionResult> BatchUpdateStatus([FromBody] BatchStatusDto dto)
        {
            var shifts = await _context.Shifts
                .Where(s => dto.ShiftIds.Contains(s.ShiftId))
                .ToListAsync();

            foreach (var shift in shifts)
            {
                shift.Status = dto.Status;
                shift.ModifiedDate = DateTime.UtcNow;
            }

            await _context.SaveChangesAsync();

            return Ok(new { Message = $"Cập nhật trạng thái {shifts.Count} ca thành công" });
        }

        // DELETE: api/shifts/batch
        [HttpDelete("batch")]
        public async Task<IActionResult> BatchDelete([FromBody] BatchDeleteDto dto)
        {
            var shifts = await _context.Shifts
                .Where(s => dto.ShiftIds.Contains(s.ShiftId))
                .ToListAsync();

            _context.Shifts.RemoveRange(shifts);
            await _context.SaveChangesAsync();

            return Ok(new { Message = $"Xóa {shifts.Count} ca thành công" });
        }
    }

    // DTO cho batch operations
    public class BatchStatusDto
    {
        public List<int> ShiftIds { get; set; } = new();
        public int Status { get; set; }
    }

    public class BatchDeleteDto
    {
        public List<int> ShiftIds { get; set; } = new();
    }
}