using GremioDeIpu.Application.DTO.Request.Parking;
using GremioDeIpu.Application.DTO.Response.Parking;
using GremioDeIpu.Application.Records.Request;

namespace GremioDeIpu.Application.Interfaces;

public interface IParkingService
{
    Task<ParkingEntryResponse> RegisterEntryAsync(CreateParkingEntryRequest request);

    Task CloseEntryAsync(Guid entryId, CloseParkingEntryRequest request);

    Task<PaginatedResult<ParkingEntryResponse>> GetHistoryAsync(
        ParkingHistorySearchRequest filter,
        int page,
        int pageSize);
}