using BeanCode.Core.Entity;
using BeanCode.Core.Enums;

namespace BeanCode.Core.DTOs
{
    public class UserDto
    {
        public int Id { get; set; }
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
        public required string Login { get; set; }
        public required Role Role { get; set; }
        public bool RememberMe { get; set; }
        public static UserDto FromEntity(User user) => new()
        {
            Id = user.Id,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Login = user.Login,
            Role = user.Role,
            RememberMe = user.RememberMe
        };
    }
}
