namespace BeanCode.Core.DTOs
{
    public class RegisterOrganizationDto
    {
        public required string Name { get; set; }
        public required string Contractor { get; set; }
        public required string City { get; set; }
        public required string Address { get; set; }
    }
}
