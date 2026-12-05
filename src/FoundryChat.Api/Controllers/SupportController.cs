using FoundryChat.Api.Models;
using FoundryChat.Application.Support;
using FoundryChat.Domain;
using Microsoft.AspNetCore.Mvc;

namespace FoundryChat.Api.Controllers;

/// <summary>
/// "More examples": the customer support story.
/// Thin controller: it checks the input and calls ISupportService.
/// </summary>
[ApiController]
[Route("api/support")]
public class SupportController(ISupportService support) : ControllerBase
{
    /// <summary>POST /api/support/summary - Example 1: prompt template</summary>
    [HttpPost("summary")]
    public async Task<ActionResult<TextResult>> Summary(TicketRequest request, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(request.TicketText)) return BadRequest("TicketText is required.");
        return new TextResult(await support.SummariseAsync(request.TicketText, ct));
    }

    /// <summary>POST /api/support/reply-draft - Example 1: prompt template</summary>
    [HttpPost("reply-draft")]
    public async Task<ActionResult<TextResult>> ReplyDraft(TicketRequest request, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(request.TicketText)) return BadRequest("TicketText is required.");
        return new TextResult(await support.DraftReplyAsync(request.TicketText, ct));
    }

    /// <summary>POST /api/support/triage - Example 2: structured output</summary>
    [HttpPost("triage")]
    public async Task<ActionResult<TicketTriage>> Triage(TicketRequest request, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(request.TicketText)) return BadRequest("TicketText is required.");

        var result = await support.TriageAsync(request.TicketText, ct);

        // 422 = the request was fine, but the model did not return valid JSON
        return result.Succeeded
            ? result.Triage!
            : UnprocessableEntity(new { error = "The model did not return valid JSON.", raw = result.RawText });
    }

    /// <summary>POST /api/support/assistant/{conversationId} - Example 3: tool calling</summary>
    [HttpPost("assistant/{conversationId}")]
    public async Task<ActionResult<TextResult>> Assistant(string conversationId, ChatRequest request, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(request.Message)) return BadRequest("Message is required.");
        return new TextResult(await support.AskOrderAssistantAsync(conversationId, request.Message, ct));
    }
}
