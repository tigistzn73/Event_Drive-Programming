using Microsoft.AspNetCore.Mvc;
using MyApp.API.DTOs;
using MyApp.API.Interfaces;

namespace MyApp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CartController : ControllerBase
    {
        // =====================================
        // SERVICE
        // =====================================
        private readonly ICartService _service;

        public CartController(
            ICartService service)
        {
            _service = service;
        }

        // =====================================
        // ADD TO CART
        // =====================================
        [HttpPost("add")]
        public async Task<IActionResult> AddToCart(
            AddToCartDto dto)
        {
            var result =
                await _service
                .AddToCartAsync(dto);

            if (!result)
            {
                return BadRequest(
                    "Add To Cart Failed");
            }

            return Ok(result);
        }

        // =====================================
        // GET CART
        // =====================================
        [HttpGet("{userId}")]
        public async Task<IActionResult> Get(
            int userId)
        {
            var result =
                await _service
                .GetCartAsync(userId);

            return Ok(result);
        }

        // =====================================
        // REMOVE ITEM
        // =====================================
        [HttpDelete("{userId}/{menuItemId}")]
        public async Task<IActionResult> Remove(
            int userId,
            int menuItemId)
        {
            var result =
                await _service
                .RemoveFromCartAsync(
                    userId,
                    menuItemId);

            return Ok(result);
        }

        // =====================================
        // CLEAR CART
        // =====================================
        [HttpDelete("clear/{userId}")]
        public async Task<IActionResult> Clear(
            int userId)
        {
            var result =
                await _service
                .ClearCartAsync(userId);

            return Ok(result);
        }

        // =====================================
        // UPDATE QUANTITY
        // =====================================
        [HttpPut("{userId}/{menuItemId}/{quantity}")]
        public async Task<IActionResult>
            UpdateQuantity(
            int userId,
            int menuItemId,
            int quantity)
        {
            var result =
                await _service
                .UpdateQuantityAsync(
                    userId,
                    menuItemId,
                    quantity);

            return Ok(result);
        }
    }
}