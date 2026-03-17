using JwtBasedWebApi.Models.Dtos;
using JwtBasedWebApi.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace JwtBasedWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserAccount _userAccount;
        public UserController(IUserAccount userAccount)
        {
            _userAccount = userAccount;
        }

        [HttpPost]
        [Route("NewUser")]
        public async Task<IActionResult> CreateUser([FromBody]RegisterDto registerDto)
        {
            if (registerDto == null) { 
            
              return BadRequest();
            }

          var result =  await _userAccount.NewUser(registerDto);
            return Ok(result);
            
        }


        [HttpPost]
        [Route("Login")]
        public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
        {
            if (loginDto == null)
            {

                return BadRequest();
            }

            var result = await _userAccount.Login(loginDto);
            return Ok(result);

        }

    }
}
