using CrudProject.Models.Entities;

namespace CrudProject.Data.DummyData
{
    public class EmployeeStore
    {
        public static List<Employee> Employees { get; set; } = new List<Employee>
        {
            new Employee
            {
                Id = 1,
                Name = "Rahul Sharma",
                Email = "rahul@gmail.com",
                Department = "IT",
                Salary = 60000
            },

            new Employee
            {
                Id = 2,
                Name = "Priya Patel",
                Email = "priya@gmail.com",
                Department = "HR",
                Salary = 50000
            },

            new Employee
            {
                Id = 3,
                Name = "Amit Verma",
                Email = "amit@gmail.com",
                Department = "Finance",
                Salary = 55000
            }
        };
    }
}
