using BeanCode.Core.Enums;

namespace BeanCode.Core.DTOs
{
    public class RegisterProductDto
    {
        public required string Name { get; set; }
        public required Category Category { get; set; }
        public required decimal Price { get; set; }
    }
}
