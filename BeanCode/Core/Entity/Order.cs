using BeanCode.Core.Enums;

namespace BeanCode.Core.Entity
{
    public class Order
    {
        public int Id { get; set; }
        public int OrganizationId { get; set; }
        public Organization? Organization { get; set; }
        public virtual List<OrderPart> Products { get; set; } = new();
        public OrderStatus Status { get; set; }
        public int UserCreatedId { get; set; }
        public User? UserCreated { get; set; }
        public int? UserdeliveredId { get; set; }
        public User? Userdelivered { get; set; }
        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime DeliveredTo { get; set; }
    }
}
