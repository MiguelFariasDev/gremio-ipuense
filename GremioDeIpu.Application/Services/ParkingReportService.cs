using GremioDeIpu.Application.DTO.Request.Parking;
using GremioDeIpu.Application.DTO.Response.Parking;
using GremioDeIpu.Application.Interfaces;

namespace GremioDeIpu.Application.Services;

public class ParkingReportService : IParkingReportService
{
    public Task<ParkingDailyReportResponse> GetDailyReportAsync(DateTime date)
    {
        throw new NotImplementedException();
    }

    public Task<ParkingStatsResponse> GetStatsAsync(ParkingStatsFilterRequest filter)
    {
        throw new NotImplementedException();
    }
}