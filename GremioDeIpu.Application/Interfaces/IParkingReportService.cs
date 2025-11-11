using GremioDeIpu.Application.DTO.Request.Parking;
using GremioDeIpu.Application.DTO.Response.Parking;

namespace GremioDeIpu.Application.Interfaces;

public interface IParkingReportService
{
    Task<ParkingDailyReportResponse> GetDailyReportAsync(DateTime date);

    Task<ParkingStatsResponse> GetStatsAsync(ParkingStatsFilterRequest filter);
}