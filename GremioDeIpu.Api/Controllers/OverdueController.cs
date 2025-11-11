using GremioDeIpu.Application.DTO.Response;

namespace GremioDeIpu.Api.Controllers;

using Application.Interfaces;
using Application.ViewModels;
using Microsoft.AspNetCore.Mvc;


[ApiController]
[Route("api/[controller]")]
public class OverduePaymentsController : ControllerBase
{
    private readonly IOverduePaymentsService _service;

    public OverduePaymentsController(IOverduePaymentsService service)
    {
        _service = service;
    }

    // GET api/overduepayments
    [HttpGet]
    public async Task<ActionResult<ResultViewModel<IReadOnlyList<BancaOverdueWeeksResponse>>>> Get()
    {
        try
        {
            var data = await _service.GetOverdueWeeksAsync();
            return Ok(new ResultViewModel<IReadOnlyList<BancaOverdueWeeksResponse>>(data));
        }
        catch (Exception ex)
        {
            return StatusCode(500,
                new ResultViewModel<IReadOnlyList<BancaOverdueWeeksResponse>>(
                    $"Erro ao calcular semanas em atraso: {ex.Message}"));
        }
    }
}
