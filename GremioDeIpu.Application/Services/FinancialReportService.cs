using GremioDeIpu.Application.DTO.Request;
using GremioDeIpu.Application.DTO.Response.Financial;
using GremioDeIpu.Application.Interfaces;
using GremioDeIpu.Infrastructure.DataBase;

namespace GremioDeIpu.Application.Services;

public class FinancialReportService(AppDbContext context) : IFinancialReportService
{
    public Task<WeeklyFinancialReportResponse> GetWeeklyReportAsync(PendingWeeksByUserReportRequest request)
    {
        throw new NotImplementedException();
    }
}