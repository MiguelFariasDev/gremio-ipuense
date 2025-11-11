using System.ComponentModel.DataAnnotations;

namespace GremioDeIpu.Application.DTO.Request.Parking;

public record CloseParkingEntryRequest(
    [Required, Range(0.01, double.MaxValue)] decimal Amount,
    [Required] Guid ClosedBy
);