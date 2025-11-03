using Dapper;
using Dapper17.Context;
using Dapper17.Models;
using Dapper17.Repository.Contracts;
using System.Data;
using Dapper17.Helper;
using Dapper17.Entities;

namespace Dapper17.Repository.Service
{
    public class EmployeeService : IEmployeeContract
    {
        private readonly DapperContext _context;
        public EmployeeService(DapperContext context)
        {
            _context = context;
        }

        /// <summary>
        /// this is the method to add the employee in the database 
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task<Response> AddEmployee(EmployeeModel model)
        {
            using (var connection = _context.CreateConnection())
            {
                var parameters = new DynamicParameters();
                parameters.Add("@Name", model.Name);
                parameters.Add("@Age", model.Age);
                parameters.Add("@CompanyId", model.CompanyId);
                var result = await connection.ExecuteAsync("AddEmployee", parameters, commandType: CommandType.StoredProcedure);
                if (result > 0)
                {
                    return new Response
                    {
                        Success = true,
                        Message = "Employee added successfully"
                    };
                }
                else
                {
                    return new Response
                    {
                        Success = false,
                        Message = "Failed to add employee"
                    };
                }
            }
        }


        /// <summary>
        /// this is the method to delete the employee from the database 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<Response> DeleteEmployee(int id)
        {
            using (var connection = _context.CreateConnection())
            {
                var parameters = new DynamicParameters();
                parameters.Add("@Id", id);
                var rowsEffected = await connection.ExecuteAsync("DeleteEmployee", parameters, commandType: CommandType.StoredProcedure);
                if (rowsEffected > 0)
                {
                    return new Response
                    {
                        Success = true,
                        Message = "Employee deleted successfully"
                    };
                }
                else
                {
                    return new Response
                    {
                        Success = false,
                        Message = "Failed to delete employee"
                    };
                }
            }
        }

        /// <summary>
        /// this is the method to get a specific employee by id 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<ResponseData<Employee>> GetEmployeeById(int id)
        {
            using (var connection = _context.CreateConnection())
            {
                var parameters = new DynamicParameters();
                parameters.Add("@Id", id);
                var result = await connection.QueryFirstOrDefaultAsync<Employee>("GetEmployeeById", parameters, commandType: CommandType.StoredProcedure);
                if (result is null)
                {
                    return new ResponseData<Employee>
                    //response data is generic so its necessary to use the employee with it
                    {
                        Success = false,
                        Message = "The employee was not found in the database",
                        Data = null,
                       
                    };
                }
                else
                {
                    return new ResponseData<Employee>
                    {
                        Success = true,
                        Message = "The employee exist in the database",
                        Data = result
                    };
                }
            }
        }


        /// <summary>
        /// this is the method to get the list of employees 
        /// </summary>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public async Task<IEnumerable<Employee>> GetEmployeesAsync()
        {
            using (var connection = _context.CreateConnection())
            {
                var data = await connection.QueryAsync<Employee>("GetEmployees", commandType: CommandType.StoredProcedure);
                return data;
            }
        }


        /// <summary>
        /// this is the method to update the employee
        /// </summary>
        /// <param name="id"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public async Task<Response> UpdateEmployee(int id, EmployeeModel model)
        {
            using (var connection = _context.CreateConnection())
            {
                var parameters = new DynamicParameters();
                parameters.Add("@Id", id);
                parameters.Add("@Age", model.Age);
                parameters.Add("@Name", model.Name);
                parameters.Add("@Position", model.Position);
                parameters.Add("@CompanyId", model.CompanyId);

                var result = await connection.ExecuteAsync("UpdateEmployee", parameters, commandType: CommandType.StoredProcedure);
                if (result is 0)
                {
                    return new Response
                    {
                        Success = false,
                        Message = "Unable to add the employee in the database"
                    };
                }
                else
                {
                    return new Response
                    {
                        Success = true,
                        Message = "The Employee is updated successfully"
                    };
                }
            }
        }
    }
}
