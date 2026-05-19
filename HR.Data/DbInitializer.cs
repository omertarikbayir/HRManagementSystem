using HR.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace HR.Data
{
    // Seeds initial demo data for development/testing
    public static class DbInitializer
    {
        public static void Seed(HRDbContext context)
        {
            if (context.Employees.Any()) return;

            var employees = new[]
            {
                new Employee { FirstName = "Ahmet", LastName = "Yılmaz", Email = "ahmet@hr.com", Phone = "555-1234", HireDate = DateTime.Now.AddYears(-3), BaseSalary = 25000, Department = "IT", Position = "Senior Dev", IsActive = true },
                new Employee { FirstName = "Ayşe", LastName = "Kaya", Email = "ayse@hr.com", Phone = "555-5678", HireDate = DateTime.Now.AddYears(-1), BaseSalary = 18000, Department = "HR", Position = "Specialist", IsActive = true }
            };

            context.Employees.AddRange(employees);
            context.SaveChanges();
        }
    }
}