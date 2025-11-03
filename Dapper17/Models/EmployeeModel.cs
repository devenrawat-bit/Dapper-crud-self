namespace Dapper17.Models
{
    public class EmployeeModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Age { get; set; }
        public string Position { get; set; }= string.Empty;
        public int CompanyId { get; set; }
        //this is a foreign key in the emp table 
    }
}
