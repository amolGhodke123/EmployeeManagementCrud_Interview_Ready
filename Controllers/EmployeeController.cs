using EmployeeManagement.Business.Interfaces;
using EmployeeManagement.Models.DTOs;
using EmployeeManagement.Models.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class EmployeeController : ControllerBase
{
    private readonly IEmployeeService _employeeService;
    private readonly ILogger<EmployeeController> _logger;

    public EmployeeController(
        IEmployeeService employeeService,
        ILogger<EmployeeController> logger)
    {
        _employeeService = employeeService;
        _logger = logger;
    }

    // GET: api/employee
    [HttpGet]
    public IActionResult GetAll()
    {
        try
        {
            var employees = _employeeService.GetAll();
            return Ok(employees);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while retrieving employees.");
            return StatusCode(StatusCodes.Status500InternalServerError,
                new { message = "An error occurred while retrieving employees." });
        }
    }

    // GET: api/employee/5
    [HttpGet("{id:int}")]
    public IActionResult GetById(int id)
    {
        if (id <= 0)
            return BadRequest(new { message = "Employee ID must be greater than zero." });

        try
        {
            var employee = _employeeService.GetById(id);
            if (employee is null)
                return NotFound(new { message = $"Employee with ID {id} was not found." });

            return Ok(employee);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while retrieving employee {EmployeeId}.", id);
            return StatusCode(StatusCodes.Status500InternalServerError,
                new { message = "An error occurred while retrieving the employee." });
        }
    }

    // POST: api/employee
    [HttpPost]
    public IActionResult Create([FromBody] EmployeeRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Name) ||
            string.IsNullOrWhiteSpace(request.Email) ||
            string.IsNullOrWhiteSpace(request.Department))
        {
            return BadRequest(new { message = "Name, email, and department are required." });
        }

        if (request.Salary < 0)
            return BadRequest(new { message = "Salary cannot be negative." });

        try
        {
            var employee = new Employee
            {
                Name = request.Name.Trim(),
                Email = request.Email.Trim(),
                Department = request.Department.Trim(),
                Salary = request.Salary
            };

            // EmployeeRepository.Add returns the newly created EmployeeId.
            int newEmployeeId = _employeeService.Add(employee);
            if (newEmployeeId <= 0)
            {
                _logger.LogError("Insert employee stored procedure did not return a valid EmployeeId.");
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { message = "Employee could not be created." });
            }

            return CreatedAtAction(
                nameof(GetById),
                new { id = newEmployeeId },
                new { employeeId = newEmployeeId, message = "Employee created successfully." });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while creating employee.");
            return StatusCode(StatusCodes.Status500InternalServerError,
                new { message = "An error occurred while creating the employee." });
        }
    }

    // PUT: api/employee/5
    [HttpPut("{id:int}")]
    public IActionResult Update(int id, [FromBody] EmployeeRequest request)
    {
        if (id <= 0)
            return BadRequest(new { message = "Employee ID must be greater than zero." });

        if (string.IsNullOrWhiteSpace(request.Name) ||
            string.IsNullOrWhiteSpace(request.Email) ||
            string.IsNullOrWhiteSpace(request.Department))
        {
            return BadRequest(new { message = "Name, email, and department are required." });
        }

        if (request.Salary < 0)
            return BadRequest(new { message = "Salary cannot be negative." });

        try
        {
            // Check existence first so the API can return 404 for an unknown ID.
            if (_employeeService.GetById(id) is null)
                return NotFound(new { message = $"Employee with ID {id} was not found." });

            var employee = new Employee
            {
                EmployeeId = id,
                Name = request.Name.Trim(),
                Email = request.Email.Trim(),
                Department = request.Department.Trim(),
                Salary = request.Salary
            };

            bool updated = _employeeService.Update(employee);
            if (!updated)
                return NotFound(new { message = "Employee was not updated. Verify the employee ID." });

            return Ok(new { message = "Employee updated successfully." });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while updating employee {EmployeeId}.", id);
            return StatusCode(StatusCodes.Status500InternalServerError,
                new { message = "An error occurred while updating the employee." });
        }
    }

    // DELETE: api/employee/5
    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        if (id <= 0)
            return BadRequest(new { message = "Employee ID must be greater than zero." });

        try
        {
            bool deleted = _employeeService.Delete(id);
            if (!deleted)
                return NotFound(new { message = $"Employee with ID {id} was not found." });

            return Ok(new { message = "Employee deleted successfully." });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while deleting employee {EmployeeId}.", id);
            return StatusCode(StatusCodes.Status500InternalServerError,
                new { message = "An error occurred while deleting the employee." });
        }
    }
}
