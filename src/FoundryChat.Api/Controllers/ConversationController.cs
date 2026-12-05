using FoundryChat.Api.Models;
using FoundryChat.Application.Chat;
using FoundryChat.Application.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace FoundryChat.Api.Controllers;

/// <summary>Chat with history. Each conversation id has its own list of messages.</summary>
[ApiController]
[Route("api/conversations")]
public class ConversationController(IChatService chat) : ControllerBase
{
    /// <summary>POST /api/conversations/{id}</summary>
    [HttpPost("{id}")]
    public async Task<ActionResult<ChatReply>> Send(string id, ChatRequest request, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(request.Message))
        {
            return BadRequest("Message is required.");
        }

        return new ChatReply(await chat.SendAsync(id, request.Message, ct));
    }

    /// <summary>GET /api/conversations/{id} - shows the history that is sent to the model.</summary>
    [HttpGet("{id}")]
    public IReadOnlyList<ConversationMessage> Get(string id) => chat.GetHistory(id);

    /// <summary>DELETE /api/conversations/{id}</summary>
    [HttpDelete("{id}")]
    public IActionResult Delete(string id) => chat.DeleteConversation(id) ? NoContent() : NotFound();
}
