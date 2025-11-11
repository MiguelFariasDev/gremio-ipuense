namespace GremioDeIpu.Application.DTO.Response.Parking;

public record ParkingStatsResponse(
    DateTime From,
    DateTime To,
    int TotalPayments,
    decimal TotalAmount,
    int UniquePlates,
    int PixCount,
    int CashCount
);