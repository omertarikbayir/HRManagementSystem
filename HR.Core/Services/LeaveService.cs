using HR.Core.Models;

namespace HR.Core.Services
{
    public static class LeaveService
    {
        // Validates leave request and auto-approves short annual leaves
        public static bool ValidateAndProcessLeave(Leave leaveRequest)
        {
            var days = (leaveRequest.EndDate - leaveRequest.StartDate).Days;
            if (days <= 0) return false;
            if (leaveRequest.LeaveType == "Annual" && days <= 5)
                leaveRequest.Status = "Approved";
            return true;
        }
    }
}