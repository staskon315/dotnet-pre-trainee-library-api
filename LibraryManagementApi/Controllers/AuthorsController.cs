using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class AuthorsController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        return Ok("API eeeeeeeeeeeeeeeis running");
    }

}