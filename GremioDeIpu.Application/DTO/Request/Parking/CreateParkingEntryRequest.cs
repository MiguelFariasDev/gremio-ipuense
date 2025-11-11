using System.ComponentModel.DataAnnotations;

namespace GremioDeIpu.Application.DTO.Request.Parking;

public record CreateParkingEntryRequest(
    [Required, StringLength(10)] string Plate,
    [Required] Guid CreatedBy
);