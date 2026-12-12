using Rpi.Data.Repositories;
using Rpi.Services.Abstractions;
using Rpi.Services.Contracts;

namespace Rpi.Services.Implementations;

public class FiscalYearService(IFiscalYearRepository fiscalYears) : IFiscalYearService
{
    public async Task<IReadOnlyList<FiscalYearResponse>> GetActiveAsync(CancellationToken cancellationToken = default)
    {
        var result = await fiscalYears.GetActiveAsync(cancellationToken);
        return result.Select(FiscalYearResponse.From).ToList();
    }
}
