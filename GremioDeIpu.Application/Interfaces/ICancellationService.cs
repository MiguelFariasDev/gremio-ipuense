using GremioDeIpu.Application.DTO.Request;
using GremioDeIpu.Application.DTO.Response;
using GremioDeIpu.Application.Records.Request;

namespace GremioDeIpu.Application.Interfaces;

public interface ICancellationService
{
    Task RegisterAsync(CancellationAuditCreateRequest request);

    Task<PaginatedResult<CancellationAuditResponse>> GetAsync(
        CancellationAuditSearchRequest filter,
        int page,
        int pageSize);
}