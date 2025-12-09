using System;

namespace SmartAttendance.Api.Models
{
    public class Session
    {
        public int Id { get; set; }
        public string Course { get; set; } = string.Empty;

        public string QrCode { get; set; } = string.Empty;

        public DateTime ExpiresAt { get; set; }
    }
}
