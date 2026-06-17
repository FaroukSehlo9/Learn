using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Learn.Application.DTOS.UserDTO
{
    public class UserUpdateInput
    {
        public Guid Id { get; set; }    
        [Required]
        public string UserName { get; set; }
        
        public int RoleId { get; set; }
        [Required]
        public DateTime BirthDate { get; set; }
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        [Required]
        public string Phone { get; set; }
    }
}
