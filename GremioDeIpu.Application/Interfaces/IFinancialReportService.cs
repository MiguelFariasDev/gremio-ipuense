using GremioDeIpu.Application.DTO.Request;
using GremioDeIpu.Application.DTO.Response.Financial;

namespace GremioDeIpu.Application.Interfaces;

public interface IFinancialReportService
{
    Task<WeeklyFinancialReportResponse> GetWeeklyReportAsync(PendingWeeksByUserReportRequest request);
}