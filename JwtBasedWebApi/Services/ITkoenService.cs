using System.Security.Claims;

namespace JwtBasedWebApi.Services
{
    public interface ITkoenService
    {
        string CreateToken(IEnumerable<Claim> claims);
    }
}
