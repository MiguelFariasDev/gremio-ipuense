using GremioDeIpu.Application.DTO.Response;
using GremioDeIpu.Application.Interfaces;
using GremioDeIpu.Application.Records.Request;
using GremioDeIpu.Application.Records.Request.MiscRevenue;
using GremioDeIpu.Infrastructure.DataBase;

namespace GremioDeIpu.Application.Services;

public class MiscRevenueService(AppDbContext context) : IMiscRevenueService
{
    public Task<MiscRevenueResponse> CreateAsync(CreateMiscRevenueRequest request)
    {
        throw new NotImplementedException();
    }

    public Task<PaginatedResult<MiscRevenueResponse>> GetHistoryAsync(MiscRevenueSearchRequest filter, int page, int pageSize)
    {
        throw new NotImplementedException();
    }
}