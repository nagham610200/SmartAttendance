namespace SmartAttendance.Api.Models
{
    public class AttendanceRecord
    {
        public int Id { get; set; }

        public int StudentId { get; set; }
        public int SessionId { get; set; }

        public DateTime Timestamp { get; set; } = DateTime.Now;
    }
}
