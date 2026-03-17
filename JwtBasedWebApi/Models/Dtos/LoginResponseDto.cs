namespace JwtBasedWebApi.Models.Dtos
{
    public class LoginResponseDto
    {
        public string UserName { get; set; }
        public string Email { get; set; }
        public string Gender { get; set; }
        public string Address { get; set; }

        public string Token { get; set; }


    }
}
