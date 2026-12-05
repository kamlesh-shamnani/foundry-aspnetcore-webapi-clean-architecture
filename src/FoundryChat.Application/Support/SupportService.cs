using FoundryChat.Application.Abstractions;
using FoundryChat.Application.Contracts;
using FoundryChat.Domain;
using Microsoft.Extensions.AI;

namespace FoundryChat.Application.Support;

/// <summary>
/// INTERNAL. The three support examples. Like ChatService, it only knows IChatClient.
/// </summary>
internal sealed class SupportService(IChatClient chatClient, IConversationStore store, OrderTools orderTools) : ISupportService
{
    // ---------- Example 1: prompt templates ----------

    public Task<string> SummariseAsync(string ticketText, CancellationToken ct = default) =>
        RunTemplateAsync(SupportPrompts.Summarise, ticketText, ct);

    public Task<string> DraftReplyAsync(string ticketText, CancellationToken ct = default) =>
        RunTemplateAsync(SupportPrompts.DraftReply, ticketText, ct);

    private async Task<string> RunTemplateAsync(string systemPrompt, string ticketText, CancellationToken ct)
    {
        List<ChatMessage> messages =
        [
            new(ChatRole.System, systemPrompt),   // the job
            new(ChatRole.User, ticketText)        // the input
        ];

        // Low temperature = more focused, less creative answers. Good for business tasks.
        ChatResponse response = await chatClient.GetResponseAsync(messages, new ChatOptions { Temperature = 0.2f }, ct);
        return response.Text;
    }

    // ---------- Example 2: structured output ----------

    public async Task<TriageResult> TriageAsync(string ticketText, CancellationToken ct = default)
    {
        List<ChatMessage> messages =
        [
            new(ChatRole.System, SupportPrompts.Triage),
            new(ChatRole.User, ticketText)
        ];

        // GetResponseAsync<T> asks the model for JSON in the shape of TicketTriage,
        // then turns that JSON into a C# object.
        // useJsonSchemaResponseFormat: false puts the JSON shape into the prompt,
        // which works with more models (including local ones).
        ChatResponse<TicketTriage> response = await chatClient.GetResponseAsync<TicketTriage>(
            messages,
            new ChatOptions { Temperature = 0 },
            useJsonSchemaResponseFormat: false,
            cancellationToken: ct);

        // Small models sometimes return text that is not valid JSON
        return response.TryGetResult(out TicketTriage? triage)
            ? new TriageResult(triage, response.Text)
            : new TriageResult(null, response.Text);
    }

    // ---------- Example 3: tool calling ----------

    public async Task<string> AskOrderAssistantAsync(string conversationId, string message, CancellationToken ct = default)
    {
        // Each assistant conversation has its own history, with its own system prompt
        List<ChatMessage> history = store.GetOrCreate($"assistant-{conversationId}", SupportPrompts.OrderAssistant);
        history.Add(new ChatMessage(ChatRole.User, message));

        // Give the model two C# methods it may call. The model decides IF and WHEN to call them.
        // UseFunctionInvocation() (registered in Infrastructure) runs the method and sends the result back.
        var options = new ChatOptions
        {
            Temperature = 0,
            Tools =
            [
                AIFunctionFactory.Create(orderTools.GetOrderStatus),
                AIFunctionFactory.Create(orderTools.GetOrdersForCustomer)
            ]
        };

        ChatResponse response = await chatClient.GetResponseAsync(history, options, ct);
        history.AddMessages(response);

        return response.Text;
    }
}
