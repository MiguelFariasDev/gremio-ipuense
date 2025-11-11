using GremioDeIpu.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GremioDeIpu.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MiscRevenueController(IMiscRevenueService service) : ControllerBase
{
    
}