using Microsoft.EntityFrameworkCore;
using Misa.Fresher.ShiftManagementProject.Data.Entities;

namespace Misa.Fresher.ShiftManagementProject.Data
{
    /// <summary>
    /// DbContext - Cầu nối giữa C# code và MySQL database
    /// </summary>
    public class ShiftDbContext : DbContext
    {
        // Constructor - nhận config kết nối từ Program.cs
        public ShiftDbContext(DbContextOptions<ShiftDbContext> options) : base(options)
        {
        }

        // DbSet - Đại diện cho bảng Shifts trong MySQL
        // Dùng để: Add, Update, Delete, Query
        public DbSet<Shift> Shifts { get; set; } = null!;

        // Cấu hình bảng, indexes, constraints
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Shift>(entity =>
            {
                // Tên bảng trong MySQL
                entity.ToTable("Shifts");

                // Primary Key
                entity.HasKey(e => e.ShiftId);
                entity.Property(e => e.ShiftId).ValueGeneratedOnAdd();

                // Index cho ShiftCode - Unique (không trùng lặp)
                entity.HasIndex(e => e.ShiftCode)
                    .IsUnique()
                    .HasDatabaseName("IX_Shifts_ShiftCode");

                // Index cho ShiftName - Để tìm kiếm nhanh
                entity.HasIndex(e => e.ShiftName)
                    .HasDatabaseName("IX_Shifts_ShiftName");

                // Index cho Status - Để filter nhanh
                entity.HasIndex(e => e.Status)
                    .HasDatabaseName("IX_Shifts_Status");

                // Index cho CreatedDate - Để sort nhanh
                entity.HasIndex(e => e.CreatedDate)
                    .IsDescending()
                    .HasDatabaseName("IX_Shifts_CreatedDate");

                // Cấu hình các columns
                entity.Property(e => e.ShiftCode)
                    .HasMaxLength(20)
                    .IsRequired()
                    .HasColumnType("varchar(20)");

                entity.Property(e => e.ShiftName)
                    .HasMaxLength(50)
                    .IsRequired()
                    .HasColumnType("varchar(50)");

                // MySQL specific: TIME columns
                entity.Property(e => e.StartTime)
                    .HasColumnType("time")
                    .IsRequired();

                entity.Property(e => e.EndTime)
                    .HasColumnType("time")
                    .IsRequired();

                entity.Property(e => e.BreakStartTime)
                    .HasColumnType("time");

                entity.Property(e => e.BreakEndTime)
                    .HasColumnType("time");

                entity.Property(e => e.Description)
                    .HasColumnType("text");

                // Default values
                entity.Property(e => e.Status)
                    .HasDefaultValue(1)
                    .HasComment("0: Ngừng sử dụng, 1: Đang sử dụng");

                entity.Property(e => e.CreatedDate)
                    .HasDefaultValueSql("CURRENT_TIMESTAMP");

                entity.Property(e => e.ModifiedDate)
                    .ValueGeneratedOnUpdate()
                    .HasDefaultValueSql("CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP");

                entity.Property(e => e.CreatedBy)
                    .HasMaxLength(50)
                    .HasColumnType("varchar(50)");

                entity.Property(e => e.ModifiedBy)
                    .HasMaxLength(50)
                    .HasColumnType("varchar(50)");
            });
        }
    }
}