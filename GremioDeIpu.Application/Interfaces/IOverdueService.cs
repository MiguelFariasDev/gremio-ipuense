// Application/Interfaces/IOverduePaymentsService.cs

using GremioDeIpu.Application.DTO.Response;
using GremioDeIpu.Application.Records.Response;

namespace GremioDeIpu.Application.Interfaces;

public interface IOverduePaymentsService
{
    /// <summary>
    /// Retorna, para cada banca ativa, a quantidade de semanas em atraso.
    /// </summary>
    Task<IReadOnlyList<BancaOverdueWeeksResponse>> GetOverdueWeeksAsync(DateTime? referenceDate = null);
}