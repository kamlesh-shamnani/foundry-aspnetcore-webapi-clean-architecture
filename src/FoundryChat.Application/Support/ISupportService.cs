using FoundryChat.Application.Contracts;

namespace FoundryChat.Application.Support;

/// <summary>
/// PUBLIC. "More examples": a customer support story in three techniques.
///   1. Prompt templates  - summarise a ticket, draft a reply
///   2. Structured output - triage a ticket into a C# object
///   3. Tool calling      - an assistant that looks up real orders by calling C# methods
/// </summary>
public interface ISupportService
{
    /// <summary>Example 1: 2 or 3 bullet points about the ticket.</summary>
    Task<string> SummariseAsync(string ticketText, CancellationToken ct = default);

    /// <summary>Example 1: a short, polite reply for an agent to check before sending.</summary>
    Task<string> DraftReplyAsync(string ticketText, CancellationToken ct = default);

    /// <summary>Example 2: category, urgency, sentiment and summary as a C# object.</summary>
    Task<TriageResult> TriageAsync(string ticketText, CancellationToken ct = default);

    /// <summary>Example 3: a chat about orders. The model may call C# methods to get real order data.</summary>
    Task<string> AskOrderAssistantAsync(string conversationId, string message, CancellationToken ct = default);
}
