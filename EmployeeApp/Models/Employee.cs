using System;

namespace EmployeeApp.Models
{
    public class Employee
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public decimal Salary { get; set; }
        public DateTime DateOfJoining { get; set; }
        public virtual Department Department { get; set; }
    }
}