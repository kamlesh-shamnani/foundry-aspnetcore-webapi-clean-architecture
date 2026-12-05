using FoundryChat.Application.Abstractions;
using FoundryChat.Domain;

namespace FoundryChat.Infrastructure.Persistence;

/// <summary>
/// INTERNAL. A fake order system with a few hard-coded orders (for the order assistant example).
/// In a real shop this would call your database or another API.
/// </summary>
internal sealed class InMemoryOrderRepository : IOrderRepository
{
    private static readonly List<Order> Orders =
    [
        new("1001", "asha@example.com",  "Wireless Mouse",              "Delivered",  new DateOnly(2026, 11, 28)),
        new("1002", "asha@example.com",  "USB-C Charger",               "Shipped",    new DateOnly(2026, 12, 6)),
        new("1003", "ravi@example.com",  "Laptop Stand",                "Processing", null),
        new("1004", "maria@example.com", "Noise-Cancelling Headphones", "Cancelled",  null),
    ];

    public Order? GetById(string orderId) => Orders.FirstOrDefault(o => o.OrderId == orderId);

    public IReadOnlyList<Order> GetByCustomerEmail(string email) =>
        Orders.Where(o => o.CustomerEmail.Equals(email, StringComparison.OrdinalIgnoreCase)).ToList();
}
