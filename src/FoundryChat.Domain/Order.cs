namespace FoundryChat.Domain;

/// <summary>DOMAIN. A customer order in the online shop (used by the order assistant example).</summary>
/// <param name="OrderId">For example "1002".</param>
/// <param name="CustomerEmail">For example "asha@example.com".</param>
/// <param name="Product">For example "USB-C Charger".</param>
/// <param name="Status">Delivered, Shipped, Processing or Cancelled.</param>
/// <param name="DeliveryDate">Null when there is no delivery date yet.</param>
public record Order(string OrderId, string CustomerEmail, string Product, string Status, DateOnly? DeliveryDate);
