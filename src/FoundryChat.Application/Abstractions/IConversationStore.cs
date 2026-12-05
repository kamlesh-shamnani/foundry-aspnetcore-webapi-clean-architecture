using Microsoft.Extensions.AI;

namespace FoundryChat.Application.Abstractions;

/// <summary>
/// PUBLIC. "Keep the chat history of each conversation."
/// The model itself remembers nothing, so the app must store the history and send it every time.
/// Today Infrastructure keeps it in memory; later it could be a database or a cache,
/// and the chat logic would not change.
/// </summary>
public interface IConversationStore
{
    /// <summary>Returns the messages of a conversation. A new conversation starts with the system prompt.</summary>
    List<ChatMessage> GetOrCreate(string conversationId, string systemPrompt);

    /// <summary>Deletes a conversation. Returns false if it did not exist.</summary>
    bool Delete(string conversationId);
}
