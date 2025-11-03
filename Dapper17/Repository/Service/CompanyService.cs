using Dapper;
using System.Data;
//using System;
using Dapper17.Context;
using Dapper17.Entities;
using Dapper17.Helper;
using Dapper17.Models;
using Dapper17.Repository.Contracts;

namespace Dapper17.Repository.Service
{
    public class CompanyService : ICompanyContract
    {
        //Yeh DapperContext use karti hai to open SQL connections.
        private readonly DapperContext _context; //dapper context here is the type and _context is the variable name
        public CompanyService(DapperContext context)
        {
            _context= context;
        } //now we will open the connection using this _context variable



        /// <summary>
        /// This method adds a new company to the database.
        /// </summary>
        /// <param name="company"></param>
        /// <returns></returns>
        public async Task<Response> AddCompany(CompanyModel company)
        {
            //first we will add the data to the stored procedure 
            var parameters = new DynamicParameters();
            parameters.Add("@Name", company.Name);
            parameters.Add("@Address", company.Address);
            parameters.Add("@Country", company.Country);
            using (var connection = _context.CreateConnection()) //every time we will open a new connection to the database
            {
                await connection.ExecuteAsync("AddCompanies", parameters, commandType: CommandType.StoredProcedure);
                return new Response
                {
                    Success = true,
                    Message = "Company added successfully"
                };
            }
        }


        /// <summary>
        /// This method deletes a company from the database based on the provided ID.
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public async Task<Response> DeleteCompany(int id)
        {
            using (var connection = _context.CreateConnection())
            {
                var parameters = new DynamicParameters();
                parameters.Add("@Id", id);
               var rowsEffected= await connection.ExecuteAsync("DeleteCompanies", parameters, commandType: CommandType.StoredProcedure);
                //here the rowseffected will return int 
                //the executeasync method returns the number of rows affected by the command and the data type is int 
                if (rowsEffected is 0)
                {
                    return new Response
                    {
                        Success = false,
                        Message = $"Company with id={id} not found"
                    };
                }
                else
                {
                    return new Response
                    {
                        Success = true,
                        Message = "Company deleted successfully"
                    };
                }
            }

        }


        /// <summary>
        /// This method retrieves a list of all companies from the database asynchronously.
        /// </summary>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public async Task<IEnumerable<Company>> GetCompaniesAsync()
        {
            using (var connection = _context.CreateConnection())
            {
                var result= await connection.QueryAsync<Company>("GetCompanies", commandType: CommandType.StoredProcedure);
                return result;  
            }
        }


        /// <summary>
        /// this method retrieves a list of companies along with their employees.
        /// </summary>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public async Task<IEnumerable<Company>> GetAllCompaniesWithEmployees()
        {
            throw new NotImplementedException();
        }


        /// <summary>
        /// This method retrieves a company by its ID.
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public async Task<ResponseData<Company>> GetCompanyById(int id)
        {
            using (var connection = _context.CreateConnection())
            {
                var parameter=new DynamicParameters();
                parameter.Add("@Id", id);
                var company= await connection.QueryFirstOrDefaultAsync<Company>("GetCompanyById", parameter, commandType: CommandType.StoredProcedure);
                return new ResponseData<Company>
                {
                    Success = company is not null ? true : false,
                    Message = company is not null ? "Company retrieved successfully" : $"Company with id={id} not found",
                    Data = company
                };
            }
        }



        /// <summary>
        /// this method retrieves a company along with its employees based on the provided company ID.
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public async Task<Company?> GetCompanyWithEmployees(int id)
        {
           using(var connection = _context.CreateConnection())
            {
                var parameter=new DynamicParameters();
                parameter.Add("@Id", id);
                var data= await connection.QueryFirstOrDefaultAsync<Company>("GetCompanyWithEmployees", parameter, commandType: CommandType.StoredProcedure);
                return data;

            }
        }


        /// <summary>
        /// this method updates an existing company in the database based on the provided ID and company model.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="company"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public async Task<Response> UpdateCompany(int id, CompanyModel company)
        {
            using (var connection = _context.CreateConnection())
            {
                var parameters = new DynamicParameters();
                parameters.Add("@Id", id);
                parameters.Add("@Name", company.Name);
                parameters.Add("@Address", company.Address);
                parameters.Add("@Country", company.Country);
                var rowsEffected = await connection.ExecuteAsync("UpdateCompanies", parameters, commandType: CommandType.StoredProcedure);
                if (rowsEffected is 0)
                {
                    return (new Response
                    {
                        Success = false,
                        Message = $"Company with id={id} not found"
                    });
                }
                else
                {
                    return (new Response
                    {
                        Success = true,
                        Message = "Company updated successfully"
                    });
                }
            }
        }
    }
}
