namespace GremioDeIpu.Application.DTO.Response.Parking;

public record ParkingEntryResponse(
    Guid Id,
    string Plate,
    DateTime EntryAt,
    DateTime? ExitAt,
    decimal? Amount,
    bool IsClosed,
    Guid CreatedBy,
    Guid? ClosedBy
);