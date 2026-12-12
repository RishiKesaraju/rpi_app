using Rpi.Entities.Models;

namespace Rpi.Services.Contracts;

public sealed record FiscalYearResponse(int FiscalYearId, string Name, DateOnly StartDate, DateOnly EndDate)
{
    public static FiscalYearResponse From(FiscalYear fiscalYear) =>
        new(fiscalYear.FiscalYearId, fiscalYear.Name, fiscalYear.StartDate, fiscalYear.EndDate);
}
