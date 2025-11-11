namespace GremioDeIpu.Application.DTO.Response;

public record SystemSettingsResponse(
    string SystemName,
    string? LogoUrl
);