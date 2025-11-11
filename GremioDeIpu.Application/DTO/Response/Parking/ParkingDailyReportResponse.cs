namespace GremioDeIpu.Application.DTO.Response.Parking;

public record ParkingDailyReportResponse(
    DateTime Date,
    int TotalVehicles,
    decimal TotalAmount
);