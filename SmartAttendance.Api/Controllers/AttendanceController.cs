using Microsoft.AspNetCore.Mvc;
using SmartAttendance.Api.Data;
using SmartAttendance.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace SmartAttendance.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AttendanceController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AttendanceController(AppDbContext context)
        {
            _context = context;
        }

        // ✅ توليد QR
        [HttpPost("sessions/generate")]
        public IActionResult GenerateQR([FromBody] Session session)
        {
            session.QrCode = Guid.NewGuid().ToString(); // رمز QR فريد
            session.ExpiresAt = DateTime.Now.AddMinutes(15); // صلاحيته 15 دقيقة

            _context.Sessions.Add(session);
            _context.SaveChanges();

            return Ok(new { session.QrCode, session.Id });
        }

        // ✅ تحقق من QR
        [HttpPost("check")]
        public IActionResult CheckQR([FromBody] string qrCode)
        {
            var session = _context.Sessions.FirstOrDefault(s => s.QrCode == qrCode);

            if (session == null || session.ExpiresAt < DateTime.Now)
                return BadRequest("QR Code invalid or expired");

            return Ok(session);
        }

        // ✅ تسجيل حضور
        [HttpPost("mark")]
        public IActionResult MarkAttendance([FromBody] AttendanceRecord record)
        {
            record.Timestamp = DateTime.Now;
            _context.AttendanceRecords.Add(record);
            _context.SaveChanges();

            return Ok(new { message = "Attendance marked!" });
        }
    }
}
