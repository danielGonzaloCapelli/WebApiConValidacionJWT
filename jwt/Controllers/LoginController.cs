using jwt.Constants;
using jwt.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using static jwt.Constants.UserConstants;
namespace jwt.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoginController : ControllerBase
    {
        private readonly IConfiguration _config;

        public LoginController(IConfiguration configuration)
        {
            _config = configuration;
        }
        [HttpPost]
        public IActionResult Login(LoginUser loginUser)
        {
            var user = Authenticate(loginUser);

            if (user != null)
            {
                var token = Generate(user);
                return Ok(token);
            }

            return NotFound("No existe el usuario");

        }

        [HttpGet]

        public IActionResult Get()
        {
            var currentuser= GetCurrentUser();
            return Ok(currentuser);
        }

        private UserModel Authenticate(LoginUser userLogin)
        {
            var currenUser = UserConstants.users.FirstOrDefault(user => user.Username.ToLower() == userLogin.UserName.ToLower() &&
                        user.Password == userLogin.Password);
            if (currenUser != null)
            {
                 return (currenUser);

            }

            return null;
           
        }

        private string Generate(UserModel user)
        {
            var jwtKey = _config["JWT:key"];
            if (string.IsNullOrEmpty(jwtKey))
            {
                throw new InvalidOperationException("La clave JWT no está configurada.");
            }
            var sercureKey = new SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes(jwtKey));
            var credentials = new SigningCredentials(sercureKey, SecurityAlgorithms.HmacSha256);

                var claims = new[]
                {
                   new Claim(ClaimTypes.NameIdentifier, user.Username),
                   new Claim(ClaimTypes.Email, user.EmailAddress),
                   new Claim(ClaimTypes.GivenName, user.FirstName),
                   new Claim(ClaimTypes.Surname, user.LastName),
                   new Claim(ClaimTypes.Role, user.Rol),
                   new Claim("IdEmpresa","141"),

                };
            var token = new JwtSecurityToken(
                _config["JWT:Issuer"],
                _config["JWT:Audience"],
                claims,
                expires: DateTime.Now.AddMinutes(60),
                signingCredentials: credentials
                );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }


        private UserModel GetCurrentUser()
        {
            var identity = HttpContext.User.Identity as ClaimsIdentity;
            if (identity != null)
            {
                var userClaims = identity.Claims;
                return new UserModel
                {
                    Username = userClaims.FirstOrDefault(o => o.Type == ClaimTypes.NameIdentifier)?.Value,
                    EmailAddress = userClaims.FirstOrDefault(o => o.Type == ClaimTypes.Email)?.Value,
                    FirstName = userClaims.FirstOrDefault(o => o.Type == ClaimTypes.GivenName)?.Value,
                    LastName = userClaims.FirstOrDefault(o => o.Type == ClaimTypes.Surname)?.Value,
                    Rol = userClaims.FirstOrDefault(o => o.Type == ClaimTypes.Role)?.Value,
                };
            }
            return null;
        }
    }
}
