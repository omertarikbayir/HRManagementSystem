using HR.Core.Models;

namespace HR.Core.Services
{
    // Payroll engine - handles net salary computation with Turkish tax rules stub
    public static class SalaryCalculator
    {
        public static decimal CalculateNetSalary(decimal baseSalary, decimal bonus, decimal deductions)
        {
            // Simplified TR tax simulation: 15% income tax + fixed deductions
            var gross = baseSalary + bonus;
            var tax = gross * 0.15m;
            return gross - tax - deductions;
        }
    }
}