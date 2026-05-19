using HR.Core.Models;

namespace HR.Core.Services
{
    public static class AttendanceService
    {
        // Calculates daily presence and flags late arrivals
        public static bool ProcessAttendance(Attendance record)
        {
            if (!record.CheckIn.HasValue) return false;
            record.IsPresent = true;
            // Late check-in threshold: after 09:00
            return record.CheckIn.Value.Hours < 9;
        }
    }
}