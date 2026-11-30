namespace BeanCode.Core.DTOs
{
    public class LoginUserDto
    {
        public required string Login {  get; set; }
        public required string Password { get; set; }
        public bool RememberMe { get; set; }
    }
}
