using System.ComponentModel.DataAnnotations;

namespace GremioDeIpu.Application.Records.Request.MiscRevenue;

public record CreateMiscRevenueRequest(
    [Required, StringLength(300)] string Description,
    [Required, Range(0.01, double.MaxValue)] decimal Amount,
    [Required] Guid CreatedBy
);