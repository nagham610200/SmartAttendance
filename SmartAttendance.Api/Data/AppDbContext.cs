using Microsoft.EntityFrameworkCore;
using SmartAttendance.Api.Models;
using System.Collections.Generic;

namespace SmartAttendance.Api.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Student> Students { get; set; }
        public DbSet<Session> Sessions { get; set; }
        public DbSet<AttendanceRecord> AttendanceRecords { get; set; }
    }
}
