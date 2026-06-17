using Learn.Application.Communications;
using Learn.Application.DTOS.AuthDTO;
using Learn.Application.Models.AuthDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Learn.Application.IService
{
    public interface IAuthService
    {
        Task<GeneralResponse<AuthResponse>> Login(AuthRequest request);
        Task<GeneralResponse<RegistrationResponse>> Register(RegistrationRequest request);
       

    }
}
