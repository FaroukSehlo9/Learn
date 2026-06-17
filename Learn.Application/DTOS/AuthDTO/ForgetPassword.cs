using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Learn.Application.Models.AuthDTO
{
    public class ForgetPassword
    {
        [Required]
        public string NewPassword { get;set;}
        public string Token { get;set;}

    }
}
