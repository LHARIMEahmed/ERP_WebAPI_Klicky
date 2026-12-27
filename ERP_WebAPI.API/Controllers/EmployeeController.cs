using ERP_WebAPI.Application.Abstractions.HR;
using ERP_WebAPI.Application.DTOs.HR;
using ERP_WebAPI.Domain.Enums.HREnums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ERP_WebAPI.API.Controllers
{
    [ApiController]
    [Route("api/employees")]
    [Authorize]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeService _employeeService;

        public EmployeeController(IEmployeeService employeeService)
        {
            _employeeService = employeeService;
        }

        [HttpPost]
        public async Task<IActionResult> Create(
            CreateEmployeeRequest request,
            CancellationToken ct)
        {
            var result = await _employeeService.CreateAsync(request, ct);

            return CreatedAtAction(
                nameof(GetById),
                new { id = result.Id },
                result);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(CancellationToken ct)
        {
            var employees = await _employeeService.GetAllAsync(ct);

            return Ok(employees);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(
            Guid id,
            CancellationToken ct)
        {
            var employee = await _employeeService.GetByIdAsync(id, ct);

            if (employee is null)
                return NotFound();

            return Ok(employee);
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(
            Guid id,
            UpdateEmployeeRequest request,
            CancellationToken ct)
        {
            var employee = await _employeeService.UpdateAsync(
                id, request, ct);

            return Ok(employee);
        }

        [HttpPatch("{id:guid}/status")]
        public async Task<IActionResult> UpdateStatus(
            Guid id,
            [FromBody] EmployeeStatus status,
            CancellationToken ct)
        {
            await _employeeService.UpdateStatusAsync(id, status, ct);

            return NoContent();
        }
    }
}
