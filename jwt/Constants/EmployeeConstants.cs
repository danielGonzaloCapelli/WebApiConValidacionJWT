using jwt.Models;
namespace jwt.Constants
{
    public class EmployeeConstants
    {
        public static List<EmployeeModel> Employees = new List<EmployeeModel>()
        {
            new EmployeeModel() { FirstName = "Daniel", LastName = "Capelli", Email = "daniel.yahoo.com" },
            new EmployeeModel() { FirstName = "María", LastName = "Capelli", Email = "romina@yahoo.com" },
            new EmployeeModel() { FirstName = "Maricel", LastName = "Trejo", Email = "maricel@yahoo.com" }

        };
    }
}
