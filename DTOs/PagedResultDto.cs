namespace Misa.Fresher.ShiftManagementProject.DTOs
{
    // DTO cho phân trang
    public class PagedResultDto<T>
    {
        public List<T> Data { get; set; } = new List<T>();
        public int TotalRecords { get; set; }
        public int CurrentPage { get; set; }
        public int PageSize { get; set; }
        public int TotalPages { get; set; }
    }
}