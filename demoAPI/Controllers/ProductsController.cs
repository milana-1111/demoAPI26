using demoAPI.DTO;
using demoAPI.Models;
using demoAPI.Repositories;
using demoAPI.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using static demoAPI.DTO.ProductDTO;

namespace demoAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<ProductsController> _logger;

        public ProductsController(IUnitOfWork unitOfWork, ILogger<ProductsController> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProductDTO>>> GetAll()
        {
            var products = await _unitOfWork.Products.GetAllAsync();
            return Ok(products.Select(p => p.ToDTO()));
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<ProductDTO>> GetById(int id)
        {
            var product = await _unitOfWork.Products.GetByIdAsync(id);
            return product is null ? NotFound() : Ok(product.ToDTO());
        }

        [HttpPost]
        public async Task<ActionResult<ProductDTO>> Create(CreateProductDTO dto)
        {
            var category = await _unitOfWork.Categories.GetByIdAsync(dto.CategoryId);
            if (category is null)
                return BadRequest($"Category {dto.CategoryId} not found.");

            var product = new Product
            {
                Name = dto.Name,
                Price = dto.Price,
                CategoryId = dto.CategoryId
            };

            await _unitOfWork.Products.AddAsync(product);
            await _unitOfWork.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = product.Id }, product.ToDTO());
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult<ProductDTO>> Update(int id, UpdateProductDTO dto)
        {
            var product = await _unitOfWork.Products.GetByIdAsync(id);
            if (product is null) return NotFound();

            var category = await _unitOfWork.Categories.GetByIdAsync(dto.CategoryId);
            if (category is null)
                return BadRequest($"Category {dto.CategoryId} not found.");

            product.Name = dto.Name;
            product.Price = dto.Price;
            product.CategoryId = dto.CategoryId;

            await _unitOfWork.Products.UpdateAsync(product);
            await _unitOfWork.SaveChangesAsync();

            return Ok(product.ToDTO());
        }

        [HttpDelete("{id:int}")]
        public async Task<ActionResult> Delete(int id)
        {
            var product = await _unitOfWork.Products.GetByIdAsync(id);
            if (product is null) return NotFound();

            await _unitOfWork.Products.RemoveAsync(product);
            await _unitOfWork.SaveChangesAsync();

            return NoContent();
        }
    }
}

