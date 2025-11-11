using GremioDeIpu.Application.DTO.Response;
using GremioDeIpu.Application.Records.Request;
using GremioDeIpu.Application.Records.Request.MiscRevenue;

namespace GremioDeIpu.Application.Interfaces;

public interface IMiscRevenueService
{
    Task<MiscRevenueResponse> CreateAsync(CreateMiscRevenueRequest request);

    Task<PaginatedResult<MiscRevenueResponse>> GetHistoryAsync(
        MiscRevenueSearchRequest filter,
        int page,
        int pageSize);
}