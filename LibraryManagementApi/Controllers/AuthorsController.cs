using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class AuthorsController : ControllerBase
{
    private readonly LibraryStore Store;
    public AuthorsController(LibraryStore store) => Store = store;
    [HttpGet]
    public IActionResult Get()
    {
        return Ok("API eeeeeeeeeeeeeeeis running");
    }

}