using JwtBasedWebApi.Models;
using JwtBasedWebApi.Models.Dtos;
using Microsoft.AspNetCore.Identity;

namespace JwtBasedWebApi.Services
{
    public interface IUserAccount
    {
        Task<string> NewUser(RegisterDto registerDto);

        Task<LoginResponseDto> Login(LoginDto loginDto);



    }
}
