using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using NetflixCloneData.Data;
using NetflixCloneData.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace NetflixCloneData.Services
{
    public class AuthServices : IAuthServices
    {

        public readonly IConfiguration configuration;
        public readonly CloneContext _context;

        public AuthServices(IConfiguration configuration, CloneContext context)
        {
            this.configuration = configuration;
            _context = context;
        }



        public async Task<Models.User?> RegisterAsync(UserDto request)
        {
            if (await _context.Users.AnyAsync(u => u.Emailid == request.Emailid))
                return null;

            var user = new Models.User
            {
                Id = Guid.NewGuid(), 
                Emailid = request.Emailid
            };

            user.PasswordHash = new PasswordHasher<Models.User>()
                .HashPassword(user, request.Password);

            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();

            return user;
        }


        public async Task<string?> LoginAsync(UserDto request)
        {
            Models.User? user = await _context.Users.FirstOrDefaultAsync(u => u.Emailid == request.Emailid);

            if (user is null)
            {
                return null;
            }
            if (new PasswordHasher<Models.User>().VerifyHashedPassword(user, user.PasswordHash, request.Password) == PasswordVerificationResult.Failed)
            {
                return null;
            }


            string token = CreateToken(user);
            return token;
        }

        private string CreateToken(Models.User user)
        {
            var claims = new List<Claim>
            {
                 new Claim(ClaimTypes.Name , user.Emailid)
            };
            var key = new SymmetricSecurityKey(
                  Encoding.UTF8.GetBytes(configuration.GetValue<string>("AppSettings:Token")!)
                );
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha512);
            var tokenDescripter = new JwtSecurityToken(
                issuer: configuration.GetValue<string>("AppSettings: Issuer"),
                audience: configuration.GetValue<string>("AppSettings: Audience"),
                claims: claims  ,
                expires: DateTime.UtcNow.AddDays(1),
                signingCredentials: creds
                );
            return new JwtSecurityTokenHandler().WriteToken(tokenDescripter);
        }

    }
}
