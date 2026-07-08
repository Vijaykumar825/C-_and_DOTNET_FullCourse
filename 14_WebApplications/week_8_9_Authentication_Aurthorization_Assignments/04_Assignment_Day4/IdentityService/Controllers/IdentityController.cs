using Microsoft.AspNetCore.Mvc;

namespace IdentityService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class IdentityController : ControllerBase
{
    [HttpGet("test")]
    public IActionResult Get()
    {
        return Ok("IdentityService is working successfully behind Ocelot!");
    }
}
