using Learn.Api.ActionFilter;
using Learn.Application.Communications;
using Learn.Application.DTOS.AuthDTO;
using Learn.Application.Helpers;
using Learn.Application.IService;
using Learn.Application.Models.AuthDTO;
using Learn.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace Learn.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [LogSensitiveAction]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        public AuthController(IAuthService authenticationService)
        {
            _authService = authenticationService;
          
        }
        [HttpPost("Login")]
        public async Task<GeneralResponse<AuthResponse>> Login(AuthRequest request)
        {

           return await _authService.Login(request);
        } 
        [HttpPost("Register")]
        public async Task<GeneralResponse<RegistrationResponse>> Register(RegistrationRequest request)
        {

           return await _authService.Register(request);
        }
    }
}
