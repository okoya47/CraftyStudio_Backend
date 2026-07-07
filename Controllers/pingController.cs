using Microsoft.AspNetCore.Mvc;

namespace API_CRAFTISTIC.Controllers;

[ApiController]
[Route("api/[controller]")]
public class pingController : ControllerBase
{
    [HttpGet]
    public IActionResult Get() => Ok("pong");
}
