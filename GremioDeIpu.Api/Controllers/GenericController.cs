using Microsoft.AspNetCore.Mvc;

namespace GremioDeIpu.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public abstract class GenericController<T, S>(S service) : ControllerBase
{
    
}