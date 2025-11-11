using GremioDeIpu.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GremioDeIpu.Api.Controllers;

public class CancellationAuditController(ICancellationService service) : ControllerBase
{
    
}