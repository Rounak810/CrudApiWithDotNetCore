
using CrudProject.API.Helper;
using CrudProject.Business.Interrfaces;
using CrudProject.Models.DTOs;
using Microsoft.AspNetCore.Mvc;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace CrudProject.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeService _employeeService;

        public EmployeeController(IEmployeeService employeeService)
        {
            _employeeService = employeeService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllEmployees()
        {
            var data = await _employeeService.GetAllEmployees();

            if (data == null)
                return ApiResponseHelper.Error(
                    this, "Employee not found.", 404);

            return ApiResponseHelper.Success(
                this, data, "All employees fetched successfully");
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var data = await _employeeService.GetEmployeeById(id);

            if (data == null)
                return ApiResponseHelper.Error(
                    this, "Employee not found.", 404);

            return ApiResponseHelper.Success(
                this, data, "Employee fetched successfully.");
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateEmployeeDto dto)
        {
            var data = await _employeeService.CreateEmployee(dto);

            return ApiResponseHelper.Success(
                this, data, "Employee created successfully.", 201);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, UpdateEmployeeDto dto)
        {
            if (!await _employeeService.UpdateEmployee(id, dto))
                return ApiResponseHelper.Error(
                    this, "Employee not found.", 404);

            return ApiResponseHelper.Success(
                this, (object?)null, "Employee updated successfully.");
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            if (!await _employeeService.DeleteEmployee(id))
                return ApiResponseHelper.Error(
                    this, "Employee not found.", 404);

            return ApiResponseHelper.Success(
                this, (object?)null, "Employee deleted successfully.");
        }
    }
}
