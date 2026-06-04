using Microsoft.AspNetCore.Mvc;
using MyApp.API.DTOs;
using MyApp.API.Interfaces;

namespace MyApp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly IOrderService _service;

        public OrderController(IOrderService service)
        {
            _service = service;
        }

        // =====================================
        // GET ALL ORDERS
        // =====================================
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var orders =
                await _service.GetAllAsync();

            return Ok(orders);
        }

        // =====================================
        // GET ORDER BY ID
        // =====================================
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(
            int id)
        {
            var order =
                await _service.GetByIdAsync(id);

            if (order == null)
            {
                return NotFound();
            }

            return Ok(order);
        }

        // =====================================
        // CREATE ORDER
        // =====================================
        [HttpPost]
        public async Task<IActionResult> Create(
            CreateOrderDto dto)
        {
            var result =
                await _service.CreateAsync(dto);

            return Ok(result);
        }

        // =====================================
        // UPDATE STATUS
        // =====================================
        [HttpPut("status")]
        public async Task<IActionResult>
            UpdateStatus(
            UpdateOrderStatusDto dto)
        {
            var updated =
                await _service
                .UpdateStatusAsync(dto);

            if (!updated)
            {
                return NotFound();
            }

            return Ok();
        }

        // =====================================
        // GET INCOMING ORDERS
        // =====================================
        [HttpGet("incoming")]
        public async Task<IActionResult>
            GetIncomingOrders()
        {
            var orders =
                await _service
                .GetIncomingOrdersAsync();

            return Ok(orders);
        }

        // =====================================
        // GET PREPARING ORDERS
        // =====================================
        [HttpGet("preparing")]
        public async Task<IActionResult>
            GetPreparingOrders()
        {
            var orders =
                await _service
                .GetPreparingOrdersAsync();

            return Ok(orders);
        }

        // =====================================
        // GET READY ORDERS
        // =====================================
        [HttpGet("ready")]
        public async Task<IActionResult>
            GetReadyOrders()
        {
            var orders =
                await _service
                .GetReadyOrdersAsync();

            return Ok(orders);
        }

        // =====================================
        // GET COMPLETED ORDERS
        // =====================================
        [HttpGet("completed")]
        public async Task<IActionResult>
            GetCompletedOrders()
        {
            var orders =
                await _service
                .GetCompletedOrdersAsync(
                    DateTime.Today);

            return Ok(orders);
        }
    }
}