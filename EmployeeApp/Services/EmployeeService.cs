using EmployeeApp.Data;
using EmployeeApp.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

namespace EmployeeApp.Services
{
    public class EmployeeService
    {
        private readonly AppDbContext _context;
        public EmployeeService()
        {
            _context = new AppDbContext();
        }
        public List<Employee> GetAllEmployees()
        {
            return _context.Employees
                    .Include(e => e.Department)
                    .ToList();
        }
        public Employee GetEmployeeById(int id)
        {
            return _context.Employees
                          .Include(e => e.Department)
                          .FirstOrDefault(e => e.Id == id);
        }

        public void AddEmployee(Employee employee)
        {
            if (employee == null)
                throw new ArgumentNullException(nameof(employee));

            if (employee.Department != null)
            {
                employee.Department = _context.Departments.Find(employee.Department.Id);
            }

            _context.Employees.Add(employee);
            _context.SaveChanges();
        }

        public void UpdateEmployee(Employee employee, int? departmentId = null)
        {
            if (employee == null)
                throw new ArgumentNullException(nameof(employee));

            var existingEmployee = _context.Employees
                .Include(e => e.Department)
                .FirstOrDefault(e => e.Id == employee.Id);

            if (existingEmployee == null)
                throw new ArgumentException("Employee not found");

            // Actualizar propiedades básicas
            existingEmployee.FirstName = employee.FirstName;
            existingEmployee.LastName = employee.LastName;
            existingEmployee.Salary = employee.Salary;
            existingEmployee.DateOfJoining = employee.DateOfJoining;

            // Manejar Department usando el ID
            if (departmentId.HasValue)
            {
                var department = _context.Departments.Find(departmentId);
                existingEmployee.Department = department;
            }
            else
            {
                existingEmployee.Department = null;
            }

            _context.SaveChanges();
        }

        public void DeleteEmployee(int id)
        {
            var employee = _context.Employees.Find(id);
            if (employee != null)
            {
                _context.Employees.Remove(employee);
                _context.SaveChanges();
            }
        }

    }
}