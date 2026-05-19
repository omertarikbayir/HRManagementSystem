using System;

namespace HR.Core.Models
{
    public class Employee
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public DateTime HireDate { get; set; }
        public decimal BaseSalary { get; set; }
        public string Department { get; set; }
        public string Position { get; set; }
        public bool IsActive { get; set; } = true;
    }
}