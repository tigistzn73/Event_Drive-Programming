using Microsoft.AspNetCore.Mvc;
using MyApp.API.Interfaces;
using Microsoft.AspNetCore.Http;


namespace MyApp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DashboardController : ControllerBase
    {
        private readonly IDashboardService _service;

        public DashboardController(IDashboardService service)
        {
            _service = service;
        }

        [HttpGet("kitchen")]
        public async Task<IActionResult> Kitchen()
            => Ok(await _service.GetKitchenDashboardAsync());

        [HttpGet("delivery")]
        public async Task<IActionResult> Delivery()
            => Ok(await _service.GetDeliveryDashboardAsync());

        [HttpGet("admin")]
        public async Task<IActionResult> Admin()
            => Ok(await _service.GetAdminDashboardAsync());
    }
}

