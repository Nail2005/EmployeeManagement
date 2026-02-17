using DepartmentManagement.Models;

namespace DepartmentManagement.ViewModel
{
    public class HomeViewModel
    {
        public List<Employee> Employees { get; set; }
        public List<Department> Departments { get; set; }
        public List<Vacancy> Vacancies { get; set; }
    }
}
