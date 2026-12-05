using FoundryChat.Api.Models;
using FoundryChat.Application.Chat;
using Microsoft.AspNetCore.Mvc;

namespace FoundryChat.Api.Controllers;

/// <summary>
/// One question, one answer (no history), and the same with streaming.
/// Thin controller: it checks the input and calls IChatService. It does not know any AI provider.
/// </summary>
[ApiController]
[Route("api/chat")]
public class ChatController(IChatService chat) : ControllerBase
{
    /// <summary>POST /api/chat</summary>
    [HttpPost]
    public async Task<ActionResult<ChatReply>> Ask(ChatRequest request, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(request.Message))
        {
            return BadRequest("Message is required.");
        }

        return new ChatReply(await chat.AskAsync(request.Message, ct));
    }

    /// <summary>POST /api/chat/stream - sends the answer piece by piece, as the model writes it.</summary>
    [HttpPost("stream")]
    public async Task Stream(ChatRequest request, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(request.Message))
        {
            Response.StatusCode = StatusCodes.Status400BadRequest;
            await Response.WriteAsync("Message is required.", ct);
            return;
        }

        Response.ContentType = "text/plain; charset=utf-8";

        await foreach (var piece in chat.StreamAsync(request.Message, ct))
        {
            await Response.WriteAsync(piece, ct);
            await Response.Body.FlushAsync(ct);   // send each piece straight away
        }
    }
}
