using Dapper17.Entities;
using Dapper17.Helper;
using System.Collections.Generic;
using Dapper17.Models;
namespace Dapper17.Repository.Contracts
{
    //this interface contains 7 methods 
    public interface ICompanyContract
    {
        Task <IEnumerable<Company>> GetCompaniesAsync();
        //this will return a list of companies asynchronously.
        Task<Company?> GetCompanyWithEmployees(int id);
        //this will return a company along with its employees based on the provided company ID. and the qmark tell that it can return null
        Task<IEnumerable<Company>> GetAllCompaniesWithEmployees();
        //this will return a list of companies along with their employees.
        Task <ResponseData<Company>> GetCompanyById(int id);
        //response data is the class in the helper folder that will return the data along with the success and message
        Task <Response> AddCompany(CompanyModel company);
        //here the response is the class in the helper folder that will return the success and message only and the company model is the model in the models folder
        Task<Response> UpdateCompany(int id, CompanyModel company);
        //this will update the company based on the provided ID and company model.
        //here the model is also added because we need the new data to update the company
        //the model is dto that carry the data between processes
        Task<Response> DeleteCompany(int id);
    }
}
