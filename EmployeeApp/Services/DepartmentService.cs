using EmployeeApp.Data;
using EmployeeApp.Models;
using System.Collections.Generic;
using System.Linq;

namespace EmployeeApp.Services
{
    public class DepartmentService
    {
        private readonly AppDbContext _context;
        public DepartmentService()
        {
            _context = new AppDbContext();
        }
        public List<Department> GetAllDepartments()
        {
            return _context.Departments.ToList();
        }

        public Department GetDepartmentById(int id)
        {
            return _context.Departments.Find(id);
        }
    }
}