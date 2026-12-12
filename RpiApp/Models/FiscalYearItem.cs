namespace RpiApp.Models;

public sealed record FiscalYearItem(int FiscalYearId, string Name, DateOnly StartDate, DateOnly EndDate);
