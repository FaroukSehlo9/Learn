using Learn.Api.Extentions;
using Learn.Application.Communications;
using Learn.Application.DTOS.UserDTO;
using Learn.Domain.IService;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Learn.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : BaseApiController
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            this._userService = userService;
        }
        [HttpGet("GetAll")]
        public async Task<GeneralResponse<List<UserDto>>> GetAll()
        {
            //bool isEnglish = Request.Headers["Accept-Language"].ToString().ToLower().Contains("en");
            //Guid userId = Guid.Parse(HttpContext.GetUserId());

            return await _userService.GetAll();
        }
        [HttpGet("GetById")]
        public async Task<GeneralResponse<UserDto>> GetById(Guid Id)
        {
            //bool isEnglish = Request.Headers["Accept-Language"].ToString().ToLower().Contains("en");
            //Guid userId = Guid.Parse(HttpContext.GetUserId());

            return await _userService.GetByIdAsync(Id);
        } 
        [HttpPost("Add")]
        public async Task<GeneralResponse<Guid>> Add(UserInput Input)
        {
            //bool isEnglish = Request.Headers["Accept-Language"].ToString().ToLower().Contains("en");
            Guid userId = Guid.Parse(HttpContext.GetUserId());

            return await _userService.Add(Input, userId);
        }
        [HttpPost("Edit")]
        public async Task<GeneralResponse<Guid>> Edit(UserInput Input)
        {
            //bool isEnglish = Request.Headers["Accept-Language"].ToString().ToLower().Contains("en");
            Guid userId = Guid.Parse(HttpContext.GetUserId());

            return await _userService.Add(Input, userId);
        }[HttpPost("Add")]
        public async Task<GeneralResponse<Guid>> Add(UserUpdateInput Input)
        {
            //bool isEnglish = Request.Headers["Accept-Language"].ToString().ToLower().Contains("en");
            Guid userId = Guid.Parse(HttpContext.GetUserId());

            return await _userService.Update(Input, userId);
        }
        [HttpPost("SoftDelete")]
        public async Task<GeneralResponse<Guid>> SoftDelete(Guid Id)
        {
            //bool isEnglish = Request.Headers["Accept-Language"].ToString().ToLower().Contains("en");
           // Guid userId = Guid.Parse(HttpContext.GetUserId());

            return await _userService.SoftDelete(Id);
        }  
        [HttpPost("SoftRangeDelete")]
        public async Task<GeneralResponse<List<Guid>>> SoftRangeDelete(List<Guid> Id)
        {
            //bool isEnglish = Request.Headers["Accept-Language"].ToString().ToLower().Contains("en");
           // Guid userId = Guid.Parse(HttpContext.GetUserId());

            return await _userService.SoftRangeDelete(Id);
        }
    }
}
