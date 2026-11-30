using BeanCode.Core.Services;
using Microsoft.AspNetCore.Mvc;

namespace BeanCode.Controllers
{
    public class OrderController : Controller
    {
        private readonly OrganizationService _organizationService;

        public OrderController(OrganizationService organizationService)
        {
            _organizationService = organizationService;
        }
        public async Task<IActionResult> CreateOrder()
        {
            var data = await _organizationService.GetAllOrganization();
            var data2 = await _organizationService.GetAllProduct();

            return View(model: (data, data2));
        }
    }
}
