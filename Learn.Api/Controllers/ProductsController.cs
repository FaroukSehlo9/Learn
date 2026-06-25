using Learn.Api.Extentions;
using Learn.Application.Communications;
using Learn.Application.DTOS.ProductsDTO;
using Learn.Application.IService;
using Learn.Domain.IService;
using MagicBroom.APIServices.ActionFilter;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Learn.Api.Controllers
{
    [Authorize(AuthenticationSchemes = "BasicAuthentication")]

    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {

        private readonly IProductsService _ProductsService;

        public ProductsController(IProductsService ProductsService)
        {
            this._ProductsService = ProductsService;
        }

        
        [HttpGet("GetAll")]
        public async Task<GeneralResponse<List<ProductsDto>>> GetAll()
        {
            //bool isEnglish = Request.Headers["Accept-Language"].ToString().ToLower().Contains("en");
            //Guid UserId = Guid.Parse(HttpContext.GetUserId());

            return await _ProductsService.GetAll();
        }
        [HttpGet("GetById")]
        public async Task<GeneralResponse<ProductsDto>> GetById(Guid Id)
        {
            //bool isEnglish = Request.Headers["Accept-Language"].ToString().ToLower().Contains("en");
            //Guid UserId = Guid.Parse(HttpContext.GetUserId());

            return await _ProductsService.GetByIdAsync(Id);
        }
        [HttpPost("Add")]
        public async Task<GeneralResponse<Guid>> Add(ProductsInput Input)
        {
            //bool isEnglish = Request.Headers["Accept-Language"].ToString().ToLower().Contains("en");
            Guid UserId = Guid.Parse(HttpContext.GetUserId());

            return await _ProductsService.Add(Input);
        }
        [HttpPost("Edit")]
        public async Task<GeneralResponse<Guid>> Edit(ProductsInput Input)
        {
            //bool isEnglish = Request.Headers["Accept-Language"].ToString().ToLower().Contains("en");
            //Guid UserId = Guid.Parse(HttpContext.GetUserId());

            return await _ProductsService.Add(Input);
        }
       
        [HttpPost("SoftDelete")]
        public async Task<GeneralResponse<Guid>> SoftDelete(Guid Id)
        {
            //bool isEnglish = Request.Headers["Accept-Language"].ToString().ToLower().Contains("en");
            //Guid UserId = Guid.Parse(HttpContext.GetUserId());

            return await _ProductsService.SoftDelete(Id);
        }
        [HttpPost("SoftRangeDelete")]
        public async Task<GeneralResponse<List<Guid>>> SoftRangeDelete(List<Guid> Id)
        {
            //bool isEnglish = Request.Headers["Accept-Language"].ToString().ToLower().Contains("en");
            //Guid UserId = Guid.Parse(HttpContext.GetUserId());

            return await _ProductsService.SoftRangeDelete(Id);
        }
    }
}
