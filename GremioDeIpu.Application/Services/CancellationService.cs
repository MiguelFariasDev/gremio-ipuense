using GremioDeIpu.Application.DTO.Request;
using GremioDeIpu.Application.DTO.Response;
using GremioDeIpu.Application.Interfaces;
using GremioDeIpu.Application.Records.Request;
using GremioDeIpu.Infrastructure.DataBase;

namespace GremioDeIpu.Application.Services;

public class CancellationService(AppDbContext context) : ICancellationService
{
    public async Task RegisterAsync(CancellationAuditCreateRequest request)
    {
        return;
    }

    public async Task<PaginatedResult<CancellationAuditResponse>> GetAsync(CancellationAuditSearchRequest filter, int page, int pageSize)
    {
        return null;
    }
}