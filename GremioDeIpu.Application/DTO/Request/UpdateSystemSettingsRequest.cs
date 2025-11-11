using System.ComponentModel.DataAnnotations;

namespace GremioDeIpu.Application.DTO.Request;

public record UpdateSystemSettingsRequest(
    [Required, StringLength(150)] string SystemName,
    string? LogoUrl,
    [Required] Guid UpdatedBy
);