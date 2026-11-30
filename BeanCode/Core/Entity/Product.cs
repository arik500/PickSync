using BeanCode.Core.Enums;

namespace BeanCode.Core.Entity
{
    public class Product
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public required Category Category { get; set; }
        public required decimal Price { get; set; }
        public required bool IsActive { get; set; }
    }
}
