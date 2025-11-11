using System.ComponentModel.DataAnnotations;

namespace GremioDeIpu.Application.DTO.Request;

public record CancellationAuditCreateRequest(
    [Required, StringLength(100)] string EntityType,
    [Required] Guid EntityId,
    [Required, StringLength(200)] string Reason,
    [Required] Guid PerformedBy
);