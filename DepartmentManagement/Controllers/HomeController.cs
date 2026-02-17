using System.Diagnostics;
using DepartmentManagement.Context;
using DepartmentManagement.Models;
using DepartmentManagement.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DepartmentManagement.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;
        public HomeController(AppDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            var model = new HomeViewModel
            {
                Employees = _context.Employees.Include(e=>e.Department).ToList(),
                Departments = _context.Departments.ToList(),
                Vacancies = _context.Vacancies.ToList()
            };
            return View(model);
        }

      
    }
}
