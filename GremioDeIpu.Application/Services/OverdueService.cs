using System.Globalization;
using GremioDeIpu.Application.DTO.Response;
using GremioDeIpu.Application.Interfaces;
using GremioDeIpu.Infrastructure.DataBase;
using Microsoft.EntityFrameworkCore;

namespace GremioDeIpu.Application.Services;

public class OverduePaymentsService : IOverduePaymentsService
{
    private readonly AppDbContext _db;

    public OverduePaymentsService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<BancaOverdueWeeksResponse>> GetOverdueWeeksAsync(DateTime? referenceDate = null)
    {
        var now = (referenceDate ?? DateTime.UtcNow).Date;
        
        var bancas = await _db.Bancas
            .AsNoTracking()
            .Where(b => b.IsActive && b.StartDate <= now)
            .Select(b => new
            {
                b.Id,
                b.Name,
                b.StartDate
            })
            .OrderBy(b => b.Name)
            .ToListAsync();

        if (!bancas.Any())
            return Array.Empty<BancaOverdueWeeksResponse>();
        
        var payments = await _db.Payments
            .AsNoTracking()
            .Where(p => !p.IsCancelled && p.PaymentDate <= now)
            .Select(p => new
            {
                p.BancaId,
                p.WeekNumber,
                p.WeekYear
            })
            .ToListAsync();

        var result = new List<BancaOverdueWeeksResponse>();

        foreach (var banca in bancas)
        {
            var dueWeeks = GetDueWeeksFromStart(banca.StartDate, now);

            // Semanas pagas desta banca
            var paidWeeksForBanca = payments
                .Where(p => p.BancaId == banca.Id)
                .Select(p => (p.WeekYear, p.WeekNumber))
                .Distinct()
                .ToHashSet();

            var pendingWeeks = dueWeeks
                .Where(w => !paidWeeksForBanca.Contains((w.Year, w.Week)))
                .ToList();

            // somente os números da semana (sem ano), distintos e ordenados
            var pendingWeekNumbers = pendingWeeks
                .Select(w => w.Week)
                .Distinct()
                .OrderBy(w => w)
                .ToList();
            
            // Semanas pendentes = due - paid
            var pendingCount = dueWeeks
                .Count(w => !paidWeeksForBanca.Contains((w.Year, w.Week)));

            result.Add(new BancaOverdueWeeksResponse(
                banca.Id,
                banca.Name,
                pendingCount,
                pendingWeekNumbers
            ));
        }

        return result;
    }

    /// <summary>
    /// Gera todas as semanas (Year, Week) devidas entre a data de início da banca e a data de referência,
    /// ancorando na quinta-feira (dia de pagamento).
    /// </summary>
    private static List<(int Year, int Week)> GetDueWeeksFromStart(DateTime startDate, DateTime endDate)
    {
        var weeks = new HashSet<(int Year, int Week)>();

        // Começa na primeira quinta-feira em ou após a startDate
        var current = startDate.Date;

        while (current.DayOfWeek != DayOfWeek.Thursday)
            current = current.AddDays(1);

        // Gera uma semana por quinta até a data final
        while (current <= endDate)
        {
            var year = ISOWeek.GetYear(current);
            var week = ISOWeek.GetWeekOfYear(current);
            weeks.Add((year, week));

            current = current.AddDays(7);
        }

        return weeks.ToList();
    }
}
