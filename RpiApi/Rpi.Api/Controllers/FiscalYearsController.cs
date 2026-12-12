using Microsoft.AspNetCore.Mvc;
using Rpi.Services.Abstractions;
using Rpi.Services.Contracts;

namespace Rpi.Api.Controllers;

[ApiController]
[Route("api/fiscal-years")]
public class FiscalYearsController(IFiscalYearService fiscalYearService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<FiscalYearResponse>>> GetActive(CancellationToken cancellationToken) =>
        Ok(await fiscalYearService.GetActiveAsync(cancellationToken));
}
