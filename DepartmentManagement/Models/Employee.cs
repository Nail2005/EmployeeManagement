namespace DepartmentManagement.Models
{
    public class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Profession { get; set; }
        public decimal Price { get; set; }
        public string Status { get; set; }

        public int DepartmentId { get; set; }
        public Department Department { get; set; }

    }
}
