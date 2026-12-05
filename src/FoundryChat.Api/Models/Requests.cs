namespace FoundryChat.Api.Models;

/// <summary>Body of the chat endpoints, for example { "message": "What is an API?" }</summary>
public record ChatRequest(string Message);

/// <summary>Answer of the chat endpoints, for example { "reply": "An API is ..." }</summary>
public record ChatReply(string Reply);

/// <summary>Body of the support endpoints, for example { "ticketText": "My order has not arrived..." }</summary>
public record TicketRequest(string TicketText);

/// <summary>Answer of the support text endpoints, for example { "text": "- Order 1002 ..." }</summary>
public record TextResult(string Text);
