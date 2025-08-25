
using jwt.Models;

namespace jwt.Constants
{
    public class UserConstants
    {
        public static List<UserModel> users = new()
        {
            new UserModel { Username = "dcapelli", Password = "admin123", FirstName = "Daniel", LastName = "Capelli", EmailAddress = "daniel.capelli@yahoo.com" ,Rol="Administrator"},
            new UserModel { Username = "user1", Password = "user123", FirstName = "Romina", LastName = "Trejo", EmailAddress = "otro@yahoo.com" ,Rol="Vendedor"}
        };


    }
}
