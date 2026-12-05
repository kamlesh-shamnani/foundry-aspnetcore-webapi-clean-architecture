using Microsoft.Extensions.Hosting;

namespace FoundryChat.Infrastructure.AI;

/// <summary>
/// INTERNAL. PLUMBING. Stops Foundry Local cleanly when the app stops (for example Ctrl+C).
/// Does nothing when the provider is Azure Foundry.
/// </summary>
internal sealed class FoundryLocalLifetime : IHostedService
{
    public Task StartAsync(CancellationToken cancellationToken) => Task.CompletedTask;

    public Task StopAsync(CancellationToken cancellationToken) => FoundryLocalStarter.StopAsync();
}
