using Learn.Api.ActionFilter;
using MagicBroom.APIServices.ActionFilter;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Authorization;

using Microsoft.AspNetCore.Mvc;

namespace Learn.Api.Controllers
{

    [Authorize(AuthenticationSchemes = "BasicAuthentication")]

    public class BasicAuthController : ControllerBase
    {
    }
}
