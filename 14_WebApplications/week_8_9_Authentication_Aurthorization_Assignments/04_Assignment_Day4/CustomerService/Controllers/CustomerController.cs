using Microsoft.AspNetCore.Mvc;

namespace CustomerService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CustomerController : ControllerBase
{
    [HttpGet("test")]
    public IActionResult Get()
    {
        return Ok("CustomerService is working successfully behind Ocelot!");
    }
}
