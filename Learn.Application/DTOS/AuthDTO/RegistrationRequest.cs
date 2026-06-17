using Learn.Application.Common.SharedResources;
using System.ComponentModel.DataAnnotations;

namespace Learn.Application.Models.AuthDTO
{
    public class RegistrationRequest
    {

        [Required]
        public string UserName { get; set; }
        [Required]
        public string Password { get; set; }
        //public int RoleId { get; set; }
        [Required]
        public DateTime BirthDate { get; set; }
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        [Required]
        public string Phone { get; set; }

    }
}
