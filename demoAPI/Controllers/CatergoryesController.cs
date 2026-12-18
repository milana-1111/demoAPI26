using demoAPI.DTO;
using demoAPI.Models;
using demoAPI.Repositories;
using demoAPI.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace demoAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CatergoryesController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<CatergoryesController> _logger;
        public CatergoryesController(IUnitOfWork uow, 
            ILogger<CatergoryesController> logger)
        {
            _logger = logger;
            _unitOfWork = uow;
        }
        [HttpPost]
        public async Task<ActionResult<CategoryDTO>> AddCategory(CreateCategoryDTO dto)
        {
            Category c = new Category()
            {
                Name = dto.Name
            };

            await _unitOfWork.Categories.AddAsync(c);
            await _unitOfWork.SaveChangesAsync();
            return CreatedAtAction(nameof(AddCategory), c.ToDTO());

        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<CategoryDTO>>> GetAll()
        {
            var categories = await _unitOfWork.Categories.GetAllAsync();
           return Ok(categories.Select(c => c.ToDTO()));
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<CategoryDTO>> GetById(int id)
        {
            var cat = await _unitOfWork.Categories.GetByIdAsync(id);
            if (cat == null) return NotFound();

            else return Ok(cat.ToDTO());
        }

        [HttpDelete("{id:int}")]
        public async Task<ActionResult> DeleteById(int id)
        {
            var cat = await _unitOfWork.Categories.GetByIdAsync(id);
            if (cat != null)
            {
                await _unitOfWork.Categories.RemoveAsync(cat);
                await _unitOfWork.SaveChangesAsync();
                return Ok();
            }

            return NotFound();
        }
    }
}
