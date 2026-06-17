using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Learn.Application.DTOS.AuthDTO
{
    public class ForgetPasswordResponse
    {
        public Guid UserID { get; set; }
        public string Otp { get; set; }
    }
}
