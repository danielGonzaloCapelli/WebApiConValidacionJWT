using jwt.Models;
namespace jwt.Constants
{
    public class CountryConstants
    {
        public static List<CountryModel> countries = new()
        {
            new CountryModel { Name = "Argentina" },
            new CountryModel { Name = "Brasil" },
            new CountryModel { Name = "Chile" },
            new CountryModel { Name = "Uruguay" },
            new CountryModel { Name = "Paraguay" }
           
        };
    }
}
