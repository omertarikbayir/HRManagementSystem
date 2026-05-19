namespace HR.API.Services
{
    // Stub for Turkish e-Belge (e-document) payroll integration
    public class EBelgeService
    {
        public string SendPayrollDocument(int employeeId, byte[] pdfContent)
        {
            // Simulate API call to e-belge provider
            return $"EBelge submitted for employee {employeeId}. Status: PendingApproval";
        }
    }
}