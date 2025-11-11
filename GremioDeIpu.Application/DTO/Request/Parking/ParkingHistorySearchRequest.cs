namespace GremioDeIpu.Application.DTO.Request.Parking;

public record ParkingHistorySearchRequest(
    string? Plate,
    DateTime? From,
    DateTime? To
);