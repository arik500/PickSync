using BeanCode.Core.Enums;

namespace BeanCode.Core.Entity
{
    public sealed class User
    {
        public int Id { get; set; }
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
        public required string Login {  get; set; }
        public required Role Role { get; set; }
        public string PasswordHash {  get; set; }
        public bool RememberMe { get; set; }
    }
}
