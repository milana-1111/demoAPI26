using demoAPI.DTO;
using demoAPI.Models;
using demoAPI.Repositories;
using demoAPI.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using static demoAPI.DTO.UserDTO;

namespace demoAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<UsersController> _logger;

        public UsersController(IUnitOfWork unitOfWork, ILogger<UsersController> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<UserDTO>>> GetAll()
        {
            var users = await _unitOfWork.Users.GetAllAsync();
            return Ok(users.Select(u => u.ToDTO()));
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<UserDTO>> GetById(int id)
        {
            var user = await _unitOfWork.Users.GetByIdAsync(id);
            return user is null ? NotFound() : Ok(user.ToDTO());
        }

        [HttpPost]
        public async Task<ActionResult<UserDTO>> Create(CreateUserDTO dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Login))
                return BadRequest("Login is required.");

            var role = await _unitOfWork.Roles.GetByIdAsync(dto.RoleId);
            if (role is null)
                return BadRequest($"Role {dto.RoleId} not found.");

            var user = new User
            {
                Login = dto.Login.Trim(),
                RoleId = dto.RoleId
            };

            await _unitOfWork.Users.AddAsync(user);
            await _unitOfWork.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = user.Id }, user.ToDTO());
        }

        [HttpDelete("{id:int}")]
        public async Task<ActionResult> Delete(int id)
        {
            var user = await _unitOfWork.Users.GetByIdAsync(id);
            if (user is null) return NotFound();

            await _unitOfWork.Users.RemoveAsync(user);
            await _unitOfWork.SaveChangesAsync();

            return NoContent();
        }
    }
}
