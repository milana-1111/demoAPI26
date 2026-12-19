using demoAPI.DTO;
using demoAPI.Models;
using demoAPI.Repositories;
using demoAPI.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using static demoAPI.DTO.RoleDTO;

namespace demoAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RolesController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<RolesController> _logger;

        public RolesController(IUnitOfWork unitOfWork, ILogger<RolesController> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<RoleDTO>>> GetAll()
        {
            var roles = await _unitOfWork.Roles.GetAllAsync();
            return Ok(roles.Select(r => r.ToDTO()));
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<RoleDTO>> GetById(int id)
        {
            var role = await _unitOfWork.Roles.GetByIdAsync(id);
            return role is null ? NotFound() : Ok(role.ToDTO());
        }

        [HttpPost]
        public async Task<ActionResult<RoleDTO>> Create(CreateRoleDTO dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Description))
                return BadRequest("Description is required.");

            var role = new Role
            {
                Description = dto.Description.Trim()
            };

            await _unitOfWork.Roles.AddAsync(role);
            await _unitOfWork.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = role.Id }, role.ToDTO());
        }

        [HttpDelete("{id:int}")]
        public async Task<ActionResult> Delete(int id)
        {
            var role = await _unitOfWork.Roles.GetByIdAsync(id);
            if (role is null) return NotFound();

            await _unitOfWork.Roles.RemoveAsync(role);
            await _unitOfWork.SaveChangesAsync();

            return NoContent();
        }
    }
}
