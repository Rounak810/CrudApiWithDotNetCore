using System.Data;
using CrudProject.Data.Connections;
using CrudProject.Data.DummyData;
using CrudProject.Data.Interfaces;
using CrudProject.Models.Entities;
using Dapper;

namespace CrudProject.Data.Repositories
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly DbConnectionFactory _factory;
        public EmployeeRepository(DbConnectionFactory factory)
        {
            _factory = factory;
        }
        public async Task<Employee> Add(Employee employee)
        {
            using var con = _factory.CreateConnection();

            var newId = await con.QuerySingleAsync<int>(
                "sp_InsertEmployee",
                new
                {
                    employee.Name,
                    employee.Email,
                    employee.Department,
                    employee.Salary
                },
                commandType: CommandType.StoredProcedure
            );

            employee.Id = newId;

            return employee;
        }

        public async Task<bool> Delete(int id)
        {
            using var con = _factory.CreateConnection();

            var rowsAffected = await con.QuerySingleAsync<int>(
                "sp_DeleteEmployee",
                new { Id = id },
                commandType: CommandType.StoredProcedure
            );

            return rowsAffected > 0;
        }

        public async Task<List<Employee>> GetAll()
        {
            //return EmployeeStore.Employees;
            using var con = _factory.CreateConnection();

            var employees = await con.QueryAsync<Employee>(
                "sp_GetAllEmployees",
                commandType: CommandType.StoredProcedure
            );

            return employees.AsList();
        }

        public async Task <Employee> GetById(int id)
        {
            using var con = _factory.CreateConnection();
            var employee = await con.QueryFirstOrDefaultAsync<Employee>(
                "sp_GetEmployeeById",
                new { Id = id },
                commandType: CommandType.StoredProcedure
            );
            return employee;
        }

        public async Task<bool> Update(int id, Employee employee)
        {
            using var con = _factory.CreateConnection();

            var rowsAffected = await con.QuerySingleAsync<int>(
                "sp_UpdateEmployee",
                new
                {
                    Id = id,
                    employee.Name,
                    employee.Email,
                    employee.Department,
                    employee.Salary
                },
                commandType: CommandType.StoredProcedure
            );

            return rowsAffected > 0;
        }
    }
}
