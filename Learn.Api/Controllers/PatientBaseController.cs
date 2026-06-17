using Learn.API.ActionFilter;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Learn.Api.Controllers
{
    [ServiceFilter(typeof(PatientBaseFilter))]
    public class PatientBaseController : ControllerBase
    {

    }
}
