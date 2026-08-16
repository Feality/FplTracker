using FplTracker.Infrastructure.Services;
using Microsoft.AspNetCore.Mvc;

namespace FplTracker.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SyncController : ControllerBase
{
    private readonly FplSyncService _syncService;

    public SyncController(FplSyncService syncService)
    {
        _syncService = syncService;
    }

    [HttpPost]
    public async Task<IActionResult> SyncAll(CancellationToken ct)
    {
        await _syncService.SyncAllAsync(ct);
        return Ok(new { message = "Sync completed successfully." });
    }
}
