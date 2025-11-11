namespace GremioDeIpu.Application.DTO.Request;

public record DashboardFilterRequest(
    DateTime? From,                 // se null, o service define (ex.: mês atual)
    DateTime? To,                   // idem
    Guid? UserId,                   // visão focada em 1 usuário; null = visão geral admin
    Guid? BancaId,                  // filtro opcional por banca
    bool IncludeParking = true,
    bool IncludeAccountsPayable = true,
    bool IncludeExpenses = true,
    bool IncludeRevenues = true
);