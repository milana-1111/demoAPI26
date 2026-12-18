using System.ComponentModel.DataAnnotations;

namespace demoAPI.DTO
{
    public class CategoryDTO
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }

    public class CreateCategoryDTO
    {
        [Required]
        [Length(10, 30, ErrorMessage ="длина имени от 10 до 30")]
        public string Name { get; set; } = string.Empty;
    }
}
