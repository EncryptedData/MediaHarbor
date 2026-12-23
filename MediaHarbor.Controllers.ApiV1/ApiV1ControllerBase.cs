using System.Net.Mime;

namespace MediaHarbor.Controllers.ApiV1;

[Route("api/v1/[controller]")]
[ApiController]
[Produces(MediaTypeNames.Application.Json)]
public abstract class ApiV1ControllerBase : ControllerBase
{
}