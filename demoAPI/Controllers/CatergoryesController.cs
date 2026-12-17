using demoAPI.Models;
using demoAPI.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace demoAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CatergoryesController : ControllerBase
    {
        private readonly IRepository<Category> _repo;
        private readonly ILogger<CatergoryesController> _logger;
        public CatergoryesController(IRepository<Category> repo, 
            ILogger<CatergoryesController> logger)
        {
            _logger = logger;
            _repo = repo;
        }
        [HttpPost]
        public ActionResult AddCategory(Category c)
        {
            _repo.AddAsync(c);
            return Ok(c.Id);
        }
    }
}
