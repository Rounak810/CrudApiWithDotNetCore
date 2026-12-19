using CrudProject.Business.Interrfaces;
using CrudProject.Data.Interfaces;
using CrudProject.Models.DTOs;
using CrudProject.Models.Entities;

namespace CrudProject.Business.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepository _employeeRepository;
        public EmployeeService(IEmployeeRepository employeeRepository)
        {
            _employeeRepository = employeeRepository;
        }
        public async Task<EmployeeResponseDto> CreateEmployee(CreateEmployeeDto dto)
        {
            var employee = new Employee
            {
                Name = dto.Name,
                Email = dto.Email,
                Department = dto.Department,
                Salary = dto.Salary
            };

            var createdEmployee = await _employeeRepository.Add(employee);

            return new EmployeeResponseDto
            {
                Id = createdEmployee.Id,
                Name = createdEmployee.Name,
                Email = createdEmployee.Email,
                Department = createdEmployee.Department,
                Salary = createdEmployee.Salary
            };
        }

        public async Task<bool> DeleteEmployee(int id)
        {
            return await _employeeRepository.Delete(id);
        }

        public async Task<List<EmployeeResponseDto>> GetAllEmployees()
        {
            var employees = await _employeeRepository.GetAll();

            return employees.Select(e => new EmployeeResponseDto
            {
                Id = e.Id,
                Name = e.Name,
                Email = e.Email,
                Department = e.Department,
                Salary = e.Salary
            }).ToList();
        }

        public async Task<EmployeeResponseDto?> GetEmployeeById(int id)
        {
            var employee = await _employeeRepository.GetById(id);

            if (employee == null)
                return null;

            return new EmployeeResponseDto
            {
                Id = employee.Id,
                Name = employee.Name,
                Email = employee.Email,
                Department = employee.Department,
                Salary = employee.Salary
            };
        }


        public async Task<bool> UpdateEmployee(int id, UpdateEmployeeDto dto)
        {
            var employee = new Employee
            {
                Name = dto.Name,
                Email = dto.Email,
                Department = dto.Department,
                Salary = dto.Salary
            };

            return await _employeeRepository.Update(id, employee);
        }
    }
}
