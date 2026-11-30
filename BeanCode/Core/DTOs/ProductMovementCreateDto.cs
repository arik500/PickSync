using BeanCode.Core.Entity;

namespace BeanCode.Core.DTOs
{
    public class ProductMovementCreateDto
    {
        public required Product Product { get; set; }
        public int ValueBefore { get; set; }
        public int ValueAfter { get; set; }
    }
}
