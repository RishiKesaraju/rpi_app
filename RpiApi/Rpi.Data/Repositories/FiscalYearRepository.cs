using Microsoft.EntityFrameworkCore;
using Rpi.Entities.Models;

namespace Rpi.Data.Repositories;

public class FiscalYearRepository(RpiDbContext context) : IFiscalYearRepository
{
    public Task<FiscalYear?> GetByIdAsync(int fiscalYearId, CancellationToken cancellationToken = default) =>
        context.FiscalYears
            .AsNoTracking()
            .FirstOrDefaultAsync(f => f.FiscalYearId == fiscalYearId, cancellationToken);

    public async Task<IReadOnlyList<FiscalYear>> GetActiveAsync(CancellationToken cancellationToken = default) =>
        await context.FiscalYears
            .AsNoTracking()
            .Where(f => f.IsActive)
            .OrderByDescending(f => f.StartDate)
            .ToListAsync(cancellationToken);
}
