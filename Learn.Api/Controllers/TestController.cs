using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Learn.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TestController : ControllerBase
    {
        //Test
        [Route("test")]
        [HttpGet]
        public string test()
        {
            return "working";
        }


        [Route("api/PostForm")]
        [HttpPost]
        public int PostForm(int Value1, int Value2)
        {
            return Value1 + Value2;
        }

        [Route("api/FromBody")]
        [HttpPost]
        public int PostBody(Input input)
        {
            return input.Value1 + input.Value2;
        }
        public class Input
        {
            public int Value1 { set; get; }
            public int Value2 { set; get; }
        }
    }
}
