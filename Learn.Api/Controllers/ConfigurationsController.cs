using Learn.Application.Models.AuthDTO;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace Learn.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ConfigurationsController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        ////IOptions is a singleton service  .
        //private readonly IOptions<AttachmentOption> _attachmentOption;

        //IOptionsSnapshot is a scoped service every request get the updates in configuration  .
        //private readonly IOptionsSnapshot<AttachmentOption> _attachmentOption;


        ////IOptionsMonitor is a singleton service  relode evry update in the same request .
        private readonly IOptionsMonitor<AttachmentOption> _attachmentOption;
        public ConfigurationsController(IConfiguration configuration ,
            IOptionsMonitor<AttachmentOption> attachmentOption)
        {
            _configuration = configuration;
            _attachmentOption = attachmentOption;
            var test = _attachmentOption.CurrentValue;
        }

        [HttpGet("get-configuration")]
        public IActionResult Get()
        {
            Thread.Sleep(10000);
            var conf = new
            {
                Environment = _configuration["Environment"],
                ConnectionStrings = _configuration.GetConnectionString("DefaultConnection"),
                Logging = _configuration["Logging:LogLevel:Microsoft.AspNetCore"],
                App = _configuration["App:CorsOrigins"],
                JwtSettings = _configuration["JwtSettings:Issuer"],
                SigningKey = _configuration["SigningKey"],
                TestKey = _configuration["TestKey"],
                Attachment =_attachmentOption.CurrentValue

            };
            return Ok(conf);
        }
}
}
