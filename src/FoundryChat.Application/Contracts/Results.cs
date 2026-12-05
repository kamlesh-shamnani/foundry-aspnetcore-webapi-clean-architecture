using FoundryChat.Domain;

namespace FoundryChat.Application.Contracts;

/// <summary>PUBLIC. One message of a conversation, as shown to the user.</summary>
/// <param name="Role">system, user or assistant.</param>
public record ConversationMessage(string Role, string Text);

/// <summary>
/// PUBLIC. The result of triaging a ticket.
/// Small models sometimes return text that is not valid JSON, so the result can fail.
/// </summary>
/// <param name="Triage">The filled-in object, or null when the model did not return valid JSON.</param>
/// <param name="RawText">What the model actually wrote (useful when it failed).</param>
public record TriageResult(TicketTriage? Triage, string RawText)
{
    public bool Succeeded => Triage is not null;
}

/// <summary>PUBLIC. Which AI provider and model are in use (shown on the web page).</summary>
public record ProviderInfo(string Provider, string Endpoint, string Model);
