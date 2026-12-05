using FoundryChat.Application.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace FoundryChat.Api.Controllers;

/// <summary>
/// GET /api/ai-info - which provider and model are in use.
/// After you switch the config, call this to prove the same API now talks to a different model.
/// </summary>
[ApiController]
[Route("api/ai-info")]
public class AiInfoController(ProviderInfo info) : ControllerBase
{
    [HttpGet]
    public ProviderInfo Get() => info;
}
