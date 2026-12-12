using Rpi.Services.Contracts;

namespace Rpi.Services.Abstractions;

public interface IFiscalYearService
{
    Task<IReadOnlyList<FiscalYearResponse>> GetActiveAsync(CancellationToken cancellationToken = default);
}
