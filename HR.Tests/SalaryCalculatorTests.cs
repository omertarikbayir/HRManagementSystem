using HR.Core.Services;
using Xunit;

namespace HR.Tests
{
    public class SalaryCalculatorTests
    {
        [Fact]
        public void CalculateNetSalary_ReturnsCorrectValue()
        {
            var net = SalaryCalculator.CalculateNetSalary(20000, 2000, 500);
            Assert.Equal(18200, net); // 22000 * 0.85 - 500
        }
    }
}