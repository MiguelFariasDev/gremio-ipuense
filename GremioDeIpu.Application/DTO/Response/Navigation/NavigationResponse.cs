using GremioDeIpu.Domain.Enums;

namespace GremioDeIpu.Application.DTO.Response.Navigation;

public record NavigationResponse(
    bool IsAdmin,
    UserType UserType, // "comum", "externo", "estacionamento", etc.
    IReadOnlyList<NavigationItemResponse> Items
);