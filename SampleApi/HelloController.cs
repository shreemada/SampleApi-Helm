using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace SampleApi;

[Route("[controller]")]
[ApiController]
public class HelloController : ControllerBase
{
    [HttpGet]
    public string Get() => "Hello from .NET 8 Web API!";
}
