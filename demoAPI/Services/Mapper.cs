using demoAPI.DTO;
using demoAPI.Models;

namespace demoAPI.Services
{
    public static class Mapper
    {
        public static CategoryDTO ToDTO(this Category c) => new CategoryDTO()
        {
            Id = c.Id,
            Name = c.Name,
        };

        public static CreateCategoryDTO ToCreateDTO(this Category c) => new CreateCategoryDTO()
        {
            Name = c.Name,
        };
    }
}
