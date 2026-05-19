using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace HR.API.Services
{
    // PDF generator using QuestPDF - creates attendance/salary reports
    public class PdfReportService
    {
        public byte[] GenerateSalaryReport(string employeeName, decimal netSalary)
        {
            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Margin(50);
                    page.Header().Text("Maaş Raporu / Salary Report").FontSize(20);
                    page.Content().Text($"Personel: {employeeName}\nNet Maaş: {netSalary:C}");
                });
            });
            return document.GeneratePdf();
        }
    }
}