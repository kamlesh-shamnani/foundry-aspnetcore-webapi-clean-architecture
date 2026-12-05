using FoundryChat.Application.Abstractions;
using FoundryChat.Application.Contracts;
using FoundryChat.Infrastructure.AI;
using FoundryChat.Infrastructure.Persistence;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace FoundryChat.Infrastructure;

/// <summary>
/// PUBLIC. Registers the Infrastructure layer. The Web API calls this in Program.cs.
/// This is the ONLY place that knows which AI provider is used.
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Reads the "AI" settings. If the provider is Local, starts Foundry Local first
    /// (async, because the first run downloads the model). Then registers one IChatClient,
    /// the conversation store and the order repository.
    /// </summary>
    public static async Task<IServiceCollection> AddInfrastructureAsync(
        this IServiceCollection services, IConfiguration configuration)
    {
        var settings = configuration.GetSection(AiSettings.SectionName).Get<AiSettings>() ?? new AiSettings();

        // 1. Local only: start Foundry Local inside the app.
        //    It tells us the local endpoint and the model ID.
        if (settings.Provider == "Local")
        {
            using var loggerFactory = LoggerFactory.Create(b => b.AddConsole());
            var (endpoint, modelId) = await FoundryLocalStarter.StartAsync(settings.Local, loggerFactory.CreateLogger("FoundryLocal"));
            settings.Local.Endpoint = endpoint;
            settings.Local.Model = modelId;
        }

        // 2. ONE IChatClient for the whole app. The factory picks Foundry Local or Azure Foundry.
        //    UseFunctionInvocation() lets the model call C# methods (tool calling).
        //    UseLogging() writes every AI call to the log.
        services.AddChatClient(_ => ChatClientFactory.Create(settings))
            .UseFunctionInvocation()
            .UseLogging();

        // 3. Where data is kept (in memory, for the demo)
        services.AddSingleton<IConversationStore, InMemoryConversationStore>();
        services.AddSingleton<IOrderRepository, InMemoryOrderRepository>();

        // 4. Provider info for /api/ai-info, and a clean stop of Foundry Local
        services.AddSingleton(new ProviderInfo(settings.Provider, settings.Current.Endpoint, settings.Current.Model));
        services.AddHostedService<FoundryLocalLifetime>();

        return services;
    }
}
