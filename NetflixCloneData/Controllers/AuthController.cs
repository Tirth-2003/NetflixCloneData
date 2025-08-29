using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using NetflixCloneData.Models;
using NetflixCloneData.Services;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace NetflixCloneData.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthServices services;

        public AuthController(IAuthServices  services) {
      
            this.services = services;
        }

        //private static User? user = new();

        [HttpPost("register")]
        public async Task<ActionResult<Models.User?>> Register(UserDto request) { 
               
              var user = await services.RegisterAsync(request);
            if (user == null) {
                return BadRequest("User already Exists");
            }
            return Ok(user);
        }

        [HttpPost("login")]
        public async Task<ActionResult<string>> Login([FromBody] UserDto request)
        {
            var token = await services.LoginAsync(request);
            if (token is null)
                return BadRequest("Email/Password is wrong!");

            return Ok( new { token });

        }

       

    }
}
