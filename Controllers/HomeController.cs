using Microsoft.AspNetCore.Mvc;

namespace OrderingSystemApi.Controllers;

[ApiController]
[Route("/")]
public class HomeController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        return Ok("Welcome to the Ordering System API!");
    }
}
