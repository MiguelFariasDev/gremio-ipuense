using GremioDeIpu.Application.DTO.Request.Parking;
using GremioDeIpu.Application.DTO.Response.Parking;
using GremioDeIpu.Application.Interfaces;
using GremioDeIpu.Application.Records.Request;

namespace GremioDeIpu.Application.Services;

public class ParkingService : IParkingService
{
    public Task<ParkingEntryResponse> RegisterEntryAsync(CreateParkingEntryRequest request)
    {
        throw new NotImplementedException();
    }

    public Task CloseEntryAsync(Guid entryId, CloseParkingEntryRequest request)
    {
        throw new NotImplementedException();
    }

    public Task<PaginatedResult<ParkingEntryResponse>> GetHistoryAsync(ParkingHistorySearchRequest filter, int page, int pageSize)
    {
        throw new NotImplementedException();
    }
}