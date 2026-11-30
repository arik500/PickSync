using BeanCode.Core.Enums;

namespace BeanCode.Core.DTOs
{
    public class RegisterUserDto
    {
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
        public required string Login { get; set; }
        public required string Password { get; set; }
        public Role Role { get; set; }
        public bool RememberMe { get; set; }
    }
}
