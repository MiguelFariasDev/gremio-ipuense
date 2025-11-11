namespace GremioDeIpu.Application.DTO.Response.Navigation;

public record NavigationItemResponse(
    string Key,    // ex: "dashboard", "accounts-payable", "parking"
    string Label,  // ex: "Dashboard", "Contas a Pagar"
    string Icon,   
    int Order      // ordem de exibição
);