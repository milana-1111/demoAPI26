using demoAPI.DTO;
using demoAPI.Models;

namespace demoAPI.Services
{
    public static class Mapper
    {
        public static ProductDTO ToDTO(this Product p) =>
        new(p.Id, p.Name, p.Price, p.CategoryId, p.Category?.Name);

        public static CartItemDTO ToDTO(this CartItem c) =>
            new(c.Id, c.UserId, c.ProductId, c.Product?.Name ?? string.Empty, c.Product?.Price ?? 0m, c.Quantity);

        public static UserDTO ToDTO(this User u) =>
            new(u.Id, u.Login, u.RoleId, u.Role?.Description);

        public static RoleDTO ToDTO(this Role r) =>
            new(r.Id, r.Description);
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
