using System.ComponentModel.DataAnnotations;

namespace first_mvc_web_app.Models
{
    public class UserModel
    {
        [Key]
        public int Id { set; get; }
        public string Username { set; get; } = null!;
        public string Email { set; get; } = null!;
        public string Password { set; get; } = null!;
    }
}
