using Rpi.Entities.Models;

namespace Rpi.Data.Repositories;

public interface IFiscalYearRepository
{
    Task<FiscalYear?> GetByIdAsync(int fiscalYearId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<FiscalYear>> GetActiveAsync(CancellationToken cancellationToken = default);
}
