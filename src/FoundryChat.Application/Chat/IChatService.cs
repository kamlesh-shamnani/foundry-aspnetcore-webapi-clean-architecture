using FoundryChat.Application.Contracts;

namespace FoundryChat.Application.Chat;

/// <summary>
/// PUBLIC. The "front door" for chatting with the model: one question, streaming, and conversations with history.
/// The real work is in ChatService, which is internal.
/// </summary>
public interface IChatService
{
    /// <summary>One question, one answer. No history.</summary>
    Task<string> AskAsync(string message, CancellationToken ct = default);

    /// <summary>One question; the answer arrives piece by piece, as the model writes it.</summary>
    IAsyncEnumerable<string> StreamAsync(string message, CancellationToken ct = default);

    /// <summary>Sends a message in a conversation. The model gets the whole history.</summary>
    Task<string> SendAsync(string conversationId, string message, CancellationToken ct = default);

    /// <summary>The history of a conversation (useful for learning what is sent to the model).</summary>
    IReadOnlyList<ConversationMessage> GetHistory(string conversationId);

    /// <summary>Deletes a conversation. Returns false if it did not exist.</summary>
    bool DeleteConversation(string conversationId);
}
