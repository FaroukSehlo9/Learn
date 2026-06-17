using MagicBroom.APIServices.ActionFilter;
using Microsoft.AspNetCore.Mvc;

namespace Learn.Api.Controllers
{
    [ServiceFilter(typeof(BaseActionFilter))]
    public class BaseApiController : ControllerBase
    {
    }
}
