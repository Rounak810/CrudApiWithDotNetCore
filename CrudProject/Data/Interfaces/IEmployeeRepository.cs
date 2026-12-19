using CrudProject.Models.Entities;

namespace CrudProject.Data.Interfaces
{
    public interface IEmployeeRepository
    {
        Task<List<Employee>> GetAll();

        Task <Employee> GetById(int id);

        Task<Employee> Add(Employee employee);

        Task<bool> Update(int id, Employee employee);

        Task<bool> Delete(int id);
    }
}
