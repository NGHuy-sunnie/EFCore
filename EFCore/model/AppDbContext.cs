using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace EFCore.model
{
    public class AppDbContext : DbContext
    {
        public DbSet<Student> Student { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Sửa lại Server cho đúng máy của bạn trước khi chạy thử
            optionsBuilder.UseSqlServer(
            "Server=localhost\\SQLEXPRESS03;" +
            "Database=QuanLySinhVienBuoi4;" +
            "Trusted_Connection=True;TrustServerCertificate=True;"
            );
        }
    }
}
