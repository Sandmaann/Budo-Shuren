using System.ComponentModel.DataAnnotations;

namespace BudoShurenWebsite.Models
{
    public class UsernameLoginModel
    {
        [Required]
        public string Email { get; set; } = string.Empty;
    }

    public class LoginModel
    {
        [Required]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;

        public bool RememberMe { get; set; }
    }
}
