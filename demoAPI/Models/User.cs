using Microsoft.AspNetCore.Identity;

namespace demoAPI.Models
{
    public class User 
    {
        public int Id { get; set; } 
        public string Login { get; set; } = string.Empty;
        public List<CartItem> CartItems { get; set; } = new();
        public int RoleId {  get; set; }
        public Role Role { get; set; } = null!;
    }
}
