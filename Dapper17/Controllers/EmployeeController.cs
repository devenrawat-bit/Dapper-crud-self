using Dapper17.Models;
using Dapper17.Repository.Contracts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Client;
using System.Runtime.InteropServices;

namespace Dapper17.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
        //the controller base is used in the webapi and the controller is used in the mvc 
    {
        private readonly IEmployeeContract _employeeContract;
        public EmployeeController(IEmployeeContract contract)
        {
            _employeeContract = contract;   
        }

        [HttpGet("get-all-emp")]
        public async Task<IActionResult> GetAllEmp()
        {
           var result= await _employeeContract.GetEmployeesAsync();
            if (result is null)
            {
                return BadRequest("Unable to get the employees");
            }
            return Ok(result);  
        }


        [HttpGet("get-by-id/{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result=await _employeeContract.GetEmployeeById(id);
            if (result is null)
            {
                return BadRequest($"Unable to get the employee by Id:{id}");
            }
            return Ok(result);
        }

        [HttpPost("add-emp")]
        public async Task<IActionResult> AddEmp([FromBody] EmployeeModel model)
        {
            var result= await _employeeContract.AddEmployee(model);
            if (result is null)
            {
                return BadRequest("Unable to add the employee");
            }
                return Ok(result);
        }

        [HttpPut("update-emp/{id}")]
        public async Task<IActionResult> UpdateEmp(int id, [FromBody] EmployeeModel model)
        {
            var result= await _employeeContract.UpdateEmployee(id,model);
            if (result.Success)
            {
            return Ok(result);
            }
                return BadRequest($"Unable to update the employee with id: {id}");
        }

        [HttpDelete("delete-emp/{id}")]
        public async Task <IActionResult> DeleteEmp(int id)
        {
            var result=await _employeeContract.DeleteEmployee(id);
            if(result is null)
            {
                return BadRequest("The user is not in the database");
            }
            return Ok("The user deleted successfully from the database");  
        }
    }
}
