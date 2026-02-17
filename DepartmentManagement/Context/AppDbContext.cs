using DepartmentManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace DepartmentManagement.Context
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Vacancy> Vacancies { get; set; }
    }
}
