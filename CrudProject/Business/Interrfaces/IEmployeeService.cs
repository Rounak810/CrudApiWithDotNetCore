using CrudProject.Models.DTOs;

namespace CrudProject.Business.Interrfaces
{
    public interface IEmployeeService
    {
        Task<List<EmployeeResponseDto>> GetAllEmployees();

        Task<EmployeeResponseDto?> GetEmployeeById(int id);

        Task<EmployeeResponseDto> CreateEmployee(CreateEmployeeDto dto);

        Task<bool> UpdateEmployee(int id, UpdateEmployeeDto dto);

        Task<bool> DeleteEmployee(int id);
    }
}
