using BeanCode.Core.Interfaces;
using BeanCode.Core.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BeanCode.Controllers
{
    [Authorize(Roles = "admin")]
    public class WarehouseController : Controller
    {
        private readonly WarehouseService _warehouseService;
        private readonly IWarehouseRepository _warehouseRepository;

        public WarehouseController(WarehouseService warehouseService, IWarehouseRepository warehouseRepository)
        {
            _warehouseService = warehouseService;
            _warehouseRepository = warehouseRepository;
        }
        public async Task<IActionResult> Receipt()
        {
            var data = await _warehouseRepository.GetAllForDisplay();

            return View(model: data);   
        }
        public IActionResult Export()
        {
            return View();
        }
        public IActionResult Register()
        {
            return View();
        }
        public async Task<IActionResult> Index()
        {
            var warehouse = await _warehouseService.GetWarehousePositions();

            return View(model: warehouse);
        }
    }
}
