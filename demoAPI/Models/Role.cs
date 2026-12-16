using Microsoft.AspNetCore.Identity;

namespace demoAPI.Models
{
    public class Role
    {
        public int Id { get; set; }
        public string Description { get; set; } = string.Empty;
        public List<User> Users { get; set; } = new();
    }
}
