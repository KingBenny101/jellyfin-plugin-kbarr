using System.Threading;
using System.Threading.Tasks;
using Jellyfin.Plugin.Kbarr.Services;
using MediaBrowser.Common.Api;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Jellyfin.Plugin.Kbarr.Api;

[ApiController]
[Route("Kbarr")]
[Authorize]
public class KbarrController : ControllerBase
{
    private readonly KbarrApiService _kbarr = new();

    [HttpGet("Search")]
    public async Task<IActionResult> Search([FromQuery] string q, CancellationToken ct)
        => Ok(await _kbarr.SearchAsync(q, ct));

    [HttpPost("Request")]
    public async Task<IActionResult> Add([FromQuery] string title, CancellationToken ct)
        => Ok(await _kbarr.RequestAsync(title, ct));

    [Authorize(Policy = Policies.RequiresElevation)]
    [HttpPost("Test")]
    public async Task<IActionResult> Test(CancellationToken ct)
        => Ok(await _kbarr.TestConnectionAsync(ct));

    [HttpGet("ClientScript")]
    [AllowAnonymous]
    public IActionResult ClientScript() => File(
        typeof(Plugin).Assembly.GetManifestResourceStream("Jellyfin.Plugin.Kbarr.Web.kbarr.js")!,
        "application/javascript");
}