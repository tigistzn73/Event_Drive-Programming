using Microsoft.AspNetCore.Mvc;
using MyApp.API.DTOs;
using MyApp.API.Interfaces;
using Microsoft.AspNetCore.Http;


namespace MyApp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentController : ControllerBase
    {
        private readonly IPaymentService _service;

        public PaymentController(IPaymentService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> Pay(CreatePaymentDto dto)
            => Ok(await _service.CreateAsync(dto));

        [HttpGet]
        public async Task<IActionResult> GetAll()
            => Ok(await _service.GetAllAsync());

        [HttpGet("{orderId}")]
        public async Task<IActionResult> GetByOrder(int orderId)
            => Ok(await _service.GetByOrderIdAsync(orderId));
    }

}

