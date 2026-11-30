using BeanCode.Core.Services;
using Microsoft.AspNetCore.Mvc;

namespace BeanCode.Controllers
{
    public class ReportController : Controller
    {
        private readonly ReportService _reportService;

        public ReportController(ReportService reportService)
        {
            _reportService = reportService;
        }

        public async Task<IActionResult> ProductMovement()
        {
            var data = await _reportService.GetAllProductMovementReportsAsync();

            return View(model: data);
        }
    }
}
