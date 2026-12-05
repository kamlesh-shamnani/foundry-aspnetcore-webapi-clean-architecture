using System.Collections.Concurrent;
using FoundryChat.Application.Abstractions;
using Microsoft.Extensions.AI;

namespace FoundryChat.Infrastructure.Persistence;

/// <summary>
/// INTERNAL. Keeps chat history in memory, one list of messages per conversation id.
/// Demo only: history is lost when the app restarts. A real app would use a database or a cache.
/// </summary>
internal sealed class InMemoryConversationStore : IConversationStore
{
    private readonly ConcurrentDictionary<string, List<ChatMessage>> _conversations = new();

    public List<ChatMessage> GetOrCreate(string conversationId, string systemPrompt) =>
        _conversations.GetOrAdd(conversationId, _ => [new ChatMessage(ChatRole.System, systemPrompt)]);

    public bool Delete(string conversationId) => _conversations.TryRemove(conversationId, out _);
}
