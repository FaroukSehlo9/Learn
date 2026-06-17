using System.ComponentModel.DataAnnotations;

namespace Learn.Application.Models.AuthDTO
{
    public class AuthRequest
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        [Required]
        public string Password { get; set; }
    }
}
