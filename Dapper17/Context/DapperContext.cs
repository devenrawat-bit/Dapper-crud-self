using System.Data;
using Microsoft.Data.SqlClient;

namespace Dapper17.Context
{
    public class DapperContext
    {
        //Ye ek helper class hai jiska kaam hai database se connection banana.

        private readonly IConfiguration _configuration;
        private readonly string _connectionString;
        //_configuration → ye ASP.NET Core ka built-in system hai jo appsettings.json ki values read karta hai.

        //_connectionString → isme tere SQL Server ka connection string store hoga
        public DapperContext(IConfiguration configuration)
        {
            _configuration = configuration;
            _connectionString = _configuration.GetConnectionString("DefaultConnection"); //the getconnectionsring is inbuilt method to get the connection string from the appsettings.json file
        }
        public IDbConnection CreateConnection() => new SqlConnection(_connectionString);
        //It’s a method that creates and returns a new connection to your SQL Server database.
    }
}
