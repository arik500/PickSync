namespace BeanCode.Core.Entity
{
    public class ProductMovement
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public User? User { get; set; }
        public List<ProductMovementPart> Products { get; set; } = new();
        public required string Description { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
