using BeanCode.Core.Entity;
using BeanCode.Core.Enums;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace BeanCode.Core.DTOs
{
    public class ProductOrderDto
    {
        public int ProductId { get; set; }
        public int Count { get; set; }
    }
    public class CreateOrderDto
    {
        [Required]
        public int OrganizationId { get; set; }
        public virtual List<ProductOrderDto> Products { get; set; } = new();
        public string? Description { get; set; }
    }
}
