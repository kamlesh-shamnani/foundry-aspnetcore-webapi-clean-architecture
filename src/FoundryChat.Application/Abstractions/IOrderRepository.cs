using FoundryChat.Domain;

namespace FoundryChat.Application.Abstractions;

/// <summary>
/// PUBLIC. "Find orders." Used by the order assistant (tool calling example).
/// Today Infrastructure returns fake orders; in a real shop this would call a database or an API.
/// </summary>
public interface IOrderRepository
{
    Order? GetById(string orderId);

    IReadOnlyList<Order> GetByCustomerEmail(string email);
}
