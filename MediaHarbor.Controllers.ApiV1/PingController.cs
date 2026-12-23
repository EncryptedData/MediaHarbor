
namespace MediaHarbor.Controllers.ApiV1;

public class PingController : ApiV1ControllerBase
{
    [HttpGet]
    public ActionResult Get()
    {
        return Ok("Pong");
    }
}