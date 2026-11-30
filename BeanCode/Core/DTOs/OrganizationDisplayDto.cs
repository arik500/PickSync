using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BeanCode.Core.DTOs
{
    public class OrganizationDisplayDto
    {
        public int Id { get; set; }
        public required string Name { get; set; }
    }
}
