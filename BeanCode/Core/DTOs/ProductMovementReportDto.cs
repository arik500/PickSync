using BeanCode.Core.Entity;

namespace BeanCode.Core.DTOs
{
    public class ProductListForProductReportDto()
    {

        public required string Name { get; set; }
        public int ValueBefore { get; set; }
        public int ValueAfter { get; set; }
    }

    public class ProductMovementReportDto
    {
        public required string UserName { get; set; }
        public required string Description { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public required List<ProductListForProductReportDto> Products { get; set; }
    }
}
