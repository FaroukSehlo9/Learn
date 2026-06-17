using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Learn.Application.DTOS.UserDTO
{
    public class UserDto
    {
        public Guid Id { get; set; }
        public string UserName { get; set; }
        
        public string Password { get; set; }
        public int RoleId { get; set; }
        public string? RoleType { get; set; }
        
        public string BirthDate { get; set; }
              
        public string Email { get; set; }
       
        public string Phone { get; set; }
        public string CreatedBy { get; set; }

         }
}
