using System.Runtime.CompilerServices;
using FoundryChat.Application.Abstractions;
using FoundryChat.Application.Contracts;
using Microsoft.Extensions.AI;

namespace FoundryChat.Application.Chat;

/// <summary>
/// INTERNAL. Chat with the model through IChatClient.
/// This class does not know which provider is used (Foundry Local or Azure Foundry).
/// </summary>
internal sealed class ChatService(IChatClient chatClient, IConversationStore store) : IChatService
{
    // The first message of every conversation. It shapes every answer.
    // The last sentence reduces hallucination (the model guessing an answer).
    internal const string DefaultSystemPrompt =
        "You are a helpful assistant. Answer in simple, plain English. " +
        "If you do not know something, say that you do not know. Do not guess.";

    public async Task<string> AskAsync(string message, CancellationToken ct = default)
    {
        ChatResponse response = await chatClient.GetResponseAsync(message, cancellationToken: ct);
        return response.Text;
    }

    public async IAsyncEnumerable<string> StreamAsync(string message, [EnumeratorCancellation] CancellationToken ct = default)
    {
        // Each update is a small piece of the answer, sent as soon as the model writes it
        await foreach (ChatResponseUpdate update in chatClient.GetStreamingResponseAsync(message, cancellationToken: ct))
        {
            yield return update.Text;
        }
    }

    public async Task<string> SendAsync(string conversationId, string message, CancellationToken ct = default)
    {
        List<ChatMessage> history = store.GetOrCreate(conversationId, DefaultSystemPrompt);

        // 1. Add the user message to the history
        history.Add(new ChatMessage(ChatRole.User, message));

        // 2. Send the WHOLE history, so the model knows what was said before
        ChatResponse response = await chatClient.GetResponseAsync(history, cancellationToken: ct);

        // 3. Save the model's answer, so the next question can refer to it
        history.AddMessages(response);

        return response.Text;
    }

    public IReadOnlyList<ConversationMessage> GetHistory(string conversationId) =>
        store.GetOrCreate(conversationId, DefaultSystemPrompt)
            .Select(m => new ConversationMessage(m.Role.Value, m.Text))
            .ToList();

    public bool DeleteConversation(string conversationId) => store.Delete(conversationId);
}
