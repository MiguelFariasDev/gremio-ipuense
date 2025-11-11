using GremioDeIpu.Application.DTO.Request;
using GremioDeIpu.Application.DTO.Response.Financial;
using GremioDeIpu.Application.Interfaces;
using GremioDeIpu.Infrastructure.DataBase;

namespace GremioDeIpu.Application.Services;

public class DashboardService(AppDbContext context) : IDashboardService
{
    public Task<DashboardSummaryResponse> GetSummaryAsync(DashboardFilterRequest request)
    {
        throw new NotImplementedException();
    }
}