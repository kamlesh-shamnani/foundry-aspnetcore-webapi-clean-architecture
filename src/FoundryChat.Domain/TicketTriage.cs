namespace FoundryChat.Domain;

/// <summary>
/// DOMAIN. The result of triaging a support ticket.
/// The AI model fills in this object (structured output) instead of writing free text.
/// </summary>
/// <param name="Category">Billing, Delivery, Technical, Account or Other.</param>
/// <param name="Urgency">Low, Medium or High.</param>
/// <param name="Sentiment">Positive, Neutral or Negative.</param>
/// <param name="Summary">One short sentence.</param>
public record TicketTriage(string Category, string Urgency, string Sentiment, string Summary);
