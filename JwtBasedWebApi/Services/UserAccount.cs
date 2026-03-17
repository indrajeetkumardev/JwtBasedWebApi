using JwtBasedWebApi.Models;
using JwtBasedWebApi.Models.Dtos;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;

namespace JwtBasedWebApi.Services
{
    public class UserAccount : IUserAccount
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ITkoenService _tokenService;

        public UserAccount(UserManager<ApplicationUser> userManager, ITkoenService tokenService)
        {
            _userManager = userManager;
            _tokenService = tokenService;
        }

        public async Task<LoginResponseDto> Login(LoginDto loginDto)
        {
           if(loginDto == null) throw new ArgumentNullException(nameof(loginDto));

            var user = await _userManager.FindByEmailAsync(loginDto.UserName);
            if(user == null)
            {
                throw new ArgumentNullException("user does not exits");
            }
          
            else 
            {
                var checkPassword = await _userManager.CheckPasswordAsync(user, loginDto.Password);
                if(checkPassword)
                {
                    var claims = new List<Claim>() {

                    new Claim(ClaimTypes.Name, user.FirstName+'-'+user.LastName),
                    new Claim(ClaimTypes.Email, user.Email),
                    new Claim(ClaimTypes.Gender, user.Gender),
                    new Claim ("Address",user.Address)

                   };

                    var token = _tokenService.CreateToken(claims);

                    LoginResponseDto loginResponseDto = new LoginResponseDto()
                    {
                        UserName = user.UserName,
                        Email = user.Email,
                        Address = user.Address,
                        Gender = user.Gender,
                        Token = token
                    };
                    return loginResponseDto;
                }
                else
                {
                    throw new ArgumentNullException("password is incoreect");
                }
                   
            }
        }

        public  async Task<string> NewUser(RegisterDto registerDto)
        {
            var userExists = _userManager.FindByEmailAsync(registerDto.Email);
            if(userExists !=null)
            {
                return "user already exist try with new email";
            }
           var  user = new ApplicationUser
            {
                FirstName = registerDto.FirstName,
                LastName = registerDto.LastName,
                Email = registerDto.Email,
                Gender = registerDto.Gender,
                Address = registerDto.Address,
                PhoneNumber = registerDto.PhoneNo,
                PinCode = registerDto.Pinno,
                NormalizedEmail = registerDto.Email,
                UserName = registerDto.Email

            };

            var result = await _userManager.CreateAsync(user,registerDto.Password);
            if (result.Succeeded) {

                return "User created successfully";
             
            }
            {
                return "Failed";
            }
          
        }
    }
}
