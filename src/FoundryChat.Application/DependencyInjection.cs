using FoundryChat.Application.Chat;
using FoundryChat.Application.Support;
using Microsoft.Extensions.DependencyInjection;

namespace FoundryChat.Application;

/// <summary>
/// PUBLIC. Registers the Application layer. The Web API calls this in Program.cs.
/// The services are internal, so this method is the only way to create them from outside.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddSingleton<IChatService, ChatService>();
        services.AddSingleton<ISupportService, SupportService>();
        services.AddSingleton<OrderTools>();
        return services;
    }
}
