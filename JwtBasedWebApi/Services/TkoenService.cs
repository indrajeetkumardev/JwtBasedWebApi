using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace JwtBasedWebApi.Services
{
    public class TkoenService : ITkoenService
    {
        private readonly IConfiguration _configuration;
        public TkoenService(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        public string CreateToken(IEnumerable<Claim> claims)
        {
            var key = new SymmetricSecurityKey(
          Encoding.UTF8.GetBytes(_configuration["Jwt:Key"])
      );

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
               var token = new JwtSecurityToken(
            issuer: _configuration["Jwt:Issuer"],
            audience: _configuration["Jwt:Audience"],
            claims: claims,
            expires: DateTime.Now.AddMinutes(
                Convert.ToDouble(_configuration["Jwt:DurationInMinutes"])
            ),
            signingCredentials: creds
        );
            string genratedtoken = new JwtSecurityTokenHandler().WriteToken(token);
            return genratedtoken;

        }
    }
}
