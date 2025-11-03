using Dapper17.Models;
using Dapper17.Repository.Contracts;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

namespace Dapper17.Controllers
{
    [Route("api/[Controller]")]
    [ApiController]
    public class CompanyController : Controller
    {
        private readonly ICompanyContract _companyContract;
        public CompanyController(ICompanyContract contract)
        {
            _companyContract = contract;
        }
        //here the injection is done and the controller will not join to the database balki di ke through ek object milta hai 
        // GET: CompanyController


        [HttpGet("get-all-companies")]
        public async Task<IActionResult> GetCompanies()
        {
           var result= await _companyContract.GetCompaniesAsync();
            if (result==null)
            {
                return BadRequest("Companies not exist");
            }
            return Ok(result);
        }



        // GET: CompanyController/Details/5
        [HttpGet("get-company-and-employee")]
        public async Task<IActionResult> GetAllCompanyAndEmployee()
        {
          var result= await _companyContract.GetAllCompaniesWithEmployees();
            if (result is null)
            {
                return BadRequest("No data found");
            }
            return Ok(result);
        }



        // GET: CompanyController/Create
        [HttpPost("add-company")]
        public async Task<IActionResult> AddComp([FromBody] CompanyModel model)
        {
            var result = await _companyContract.AddCompany(model);
            if (result is null)
            {
                return BadRequest("Unable to add the company");
            }
            return Ok(result);
        }


 
        [HttpGet("get-company/{id}")]
        public async Task<IActionResult> GetEmpId(int id) 
        {
          var result= await _companyContract.GetCompanyById(id);
            if (result is null)
            {
                return BadRequest("The employee not found");
            }
            return Ok(result);
        }



        [HttpPut("update-company/{id}")]
        public async Task<IActionResult> UpdateComp(int id, [FromBody] CompanyModel model)
        {
            var result= await _companyContract.UpdateCompany(id,model);
            if (result is null)
            {
                return BadRequest($"Unable to update the company with id {id}");
            }
                return Ok(result);
        }



        [HttpDelete("delete-company/{id}")]
        public async Task<IActionResult> DeleteComp(int id )
        {
            var result= await _companyContract.DeleteCompany(id);
            if (result is null)
            {
                return BadRequest("Unable to delete the company");
            }
                return Ok(result);
        }

        [HttpGet("get-comp-with-emp/{id}")]
        public async Task<IActionResult> GetCompanyWithEmployees(int id)
        {
            var result=await _companyContract.GetCompanyWithEmployees(id);
            if (result is null)
            {
                return BadRequest("Unable to get the data");
            }
            return Ok(result);
        }
        
    }
}
