namespace GremioDeIpu.Application.Records.Request.MiscRevenue;

public record MiscRevenueSearchRequest(
    DateTime? From,
    DateTime? To
);