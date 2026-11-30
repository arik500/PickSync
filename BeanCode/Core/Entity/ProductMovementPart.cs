namespace BeanCode.Core.Entity
{
    public class ProductMovementPart
    {
        public int Id { get; set; }
        public int ProductMovementId { get; set; }
        public int ProductId { get; set; }
        public Product? Product { get; set; }
        public int ValueBefore { get; set; }
        public int ValueAfter { get; set; }
    }
}
