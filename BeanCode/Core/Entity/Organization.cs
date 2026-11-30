namespace BeanCode.Core.Entity
{
    public class Organization
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public required string Contractor {  get; set; }
        public required string City { get; set; }
        public required string Address { get; set; }

    }
}
