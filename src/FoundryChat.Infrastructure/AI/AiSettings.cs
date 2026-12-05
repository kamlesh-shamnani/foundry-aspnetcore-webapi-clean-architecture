namespace FoundryChat.Infrastructure.AI;

/// <summary>
/// INTERNAL. Settings from the "AI" section of appsettings.json.
/// "Provider" decides which model the app talks to.
/// </summary>
internal sealed class AiSettings
{
    public const string SectionName = "AI";

    /// <summary>"Local" (Foundry Local, free) or "Foundry" (Azure Foundry, paid).</summary>
    public string Provider { get; set; } = "Local";

    public LocalSettings Local { get; set; } = new();

    public ProviderSettings Foundry { get; set; } = new();

    /// <summary>The settings of the provider in use.</summary>
    public ProviderSettings Current => Provider switch
    {
        "Local" => Local,
        "Foundry" => Foundry,
        _ => throw new InvalidOperationException($"Unknown AI provider '{Provider}'. Use 'Local' or 'Foundry'.")
    };
}

/// <summary>INTERNAL. Endpoint, model and key of one provider.</summary>
internal class ProviderSettings
{
    /// <summary>The OpenAI-style endpoint, ending in /v1.</summary>
    public string Endpoint { get; set; } = "";

    /// <summary>The model ID (Local) or deployment name (Foundry).</summary>
    public string Model { get; set; } = "";

    /// <summary>Not needed for Local. For Foundry, keep it in user-secrets, never in appsettings.json.</summary>
    public string? ApiKey { get; set; }
}

/// <summary>
/// INTERNAL. Foundry Local runs inside this app. You only choose a model alias and a port.
/// Endpoint and Model are filled in at startup by FoundryLocalStarter.
/// </summary>
internal sealed class LocalSettings : ProviderSettings
{
    /// <summary>Short model name from the Foundry Local catalog, for example "qwen2.5-0.5b" or "phi-4-mini".</summary>
    public string ModelAlias { get; set; } = "qwen2.5-0.5b";

    /// <summary>Where the local OpenAI-style service listens.</summary>
    public string WebUrl { get; set; } = "http://127.0.0.1:52495";
}
