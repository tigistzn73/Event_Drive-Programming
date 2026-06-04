using Microsoft.AspNetCore.Mvc;
using MyApp.API.DTOs;
using MyApp.API.Interfaces;
using Microsoft.AspNetCore.Http;

namespace MyApp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DeliveryController : ControllerBase
    {
        private readonly IDeliveryService _service;

        public DeliveryController(IDeliveryService service)
        {
            _service = service;
        }

        [HttpPost("assign")]
        public async Task<IActionResult> Assign(AssignDeliveryDto dto)
            => Ok(await _service.AssignAsync(dto));

        [HttpPut("pickup/{orderId}")]
        public async Task<IActionResult> PickUp(int orderId)
            => Ok(await _service.MarkPickedUpAsync(orderId));

        [HttpPut("ontheway/{orderId}")]
        public async Task<IActionResult> OnTheWay(int orderId)
            => Ok(await _service.MarkOnTheWayAsync(orderId));

        [HttpPut("delivered/{orderId}")]
        public async Task<IActionResult> Delivered(int orderId)
            => Ok(await _service.MarkDeliveredAsync(orderId));

        [HttpGet("assigned/{riderId}")]
        public async Task<IActionResult> Assigned(int riderId)
            => Ok(await _service.GetAssignedOrdersAsync(riderId));

        [HttpGet("picked/{riderId}")]
        public async Task<IActionResult> Picked(int riderId)
            => Ok(await _service.GetPickedUpOrdersAsync(riderId));

        [HttpGet("ontheway/{riderId}")]
        public async Task<IActionResult> OnWay(int riderId)
            => Ok(await _service.GetOnTheWayOrdersAsync(riderId));
    }
}

