using demoAPI.DTO;
using demoAPI.Models;
using demoAPI.Repositories;
using demoAPI.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using static demoAPI.DTO.CartItemDTO;

namespace demoAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CartItemsController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public CartItemsController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [HttpGet("user/{userId:int}")]
        public async Task<ActionResult<IEnumerable<CartItemDTO>>> GetByUser(int userId)
        {
            var items = await _unitOfWork.CartItems.GetAllAsync();
            var userItems = items.Where(i => i.UserId == userId).Select(i => i.ToDTO());
            return Ok(userItems);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<CartItemDTO>> GetById(int id)
        {
            var item = await _unitOfWork.CartItems.GetByIdAsync(id);
            return item is null ? NotFound() : Ok(item.ToDTO());
        }

        [HttpPost]
        public async Task<ActionResult<CartItemDTO>> AddOrIncrement(AddToCartDTO dto)
        {
            if (dto.Quantity <= 0)
                return BadRequest("Quantity must be greater than 0.");

            var user = await _unitOfWork.Users.GetByIdAsync(dto.UserId);
            var product = await _unitOfWork.Products.GetByIdAsync(dto.ProductId);
            if (user is null || product is null)
                return BadRequest("User or Product not found.");

            var existing = (await _unitOfWork.CartItems.GetAllAsync())
                .FirstOrDefault(i => i.UserId == dto.UserId && i.ProductId == dto.ProductId);

            if (existing is not null)
            {
                existing.Quantity += dto.Quantity;
                await _unitOfWork.CartItems.UpdateAsync(existing);
                await _unitOfWork.SaveChangesAsync();
                return Ok(existing.ToDTO());
            }

            var item = new CartItem
            {
                UserId = dto.UserId,
                ProductId = dto.ProductId,
                Quantity = dto.Quantity
            };

            await _unitOfWork.CartItems.AddAsync(item);
            await _unitOfWork.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = item.Id }, item.ToDTO());
        }

        [HttpPatch("{id:int}/quantity")]
        public async Task<ActionResult<CartItemDTO>> UpdateQuantity(int id, UpdateCartItemQuantityDTO dto)
        {
            var item = await _unitOfWork.CartItems.GetByIdAsync(id);
            if (item is null) return NotFound();

            if (dto.Quantity <= 0)
            {
                await _unitOfWork.CartItems.RemoveAsync(item);
                await _unitOfWork.SaveChangesAsync();
                return NoContent();
            }

            item.Quantity = dto.Quantity;
            await _unitOfWork.CartItems.UpdateAsync(item);
            await _unitOfWork.SaveChangesAsync();

            return Ok(item.ToDTO());
        }

        [HttpDelete("{id:int}")]
        public async Task<ActionResult> Delete(int id)
        {
            var item = await _unitOfWork.CartItems.GetByIdAsync(id);
            if (item is null) return NotFound();

            await _unitOfWork.CartItems.RemoveAsync(item);
            await _unitOfWork.SaveChangesAsync();

            return NoContent();
        }
    }
}
