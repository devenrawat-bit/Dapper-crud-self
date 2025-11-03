using Dapper17.Entities;
using Dapper17.Helper;
using Dapper17.Models;

namespace Dapper17.Repository.Contracts
{
    //this has 5 methods 
    public interface IEmployeeContract
    {
        Task <IEnumerable<Employee>> GetEmployeesAsync();
        //this will return a list of employees asynchronously.
        Task <ResponseData<Employee>> GetEmployeeById(int id);
        //this will return an employee based on the provided ID. and the qmark tell that it can return null
        Task<Response> AddEmployee(EmployeeModel model);
        //this will add a new employee based on the provided employee model.
        Task<Response> UpdateEmployee(int id, EmployeeModel model);
        //this will update the employee based on the provided ID and employee model.
        Task<Response> DeleteEmployee(int id);
        //this will delete the employee based on the provided ID.
    }
}
