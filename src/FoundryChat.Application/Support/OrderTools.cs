using System.ComponentModel;
using FoundryChat.Application.Abstractions;

namespace FoundryChat.Application.Support;

/// <summary>
/// INTERNAL. The C# methods the AI model may call (tool calling).
/// The [Description] text tells the model WHEN and HOW to use each method.
/// The model never runs code itself: it asks, and the app runs the method.
/// </summary>
internal sealed class OrderTools(IOrderRepository orders)
{
    [Description("Gets the status and delivery date of one order by its order ID, for example 1002.")]
    public string GetOrderStatus(
        [Description("The order ID, for example 1002")] string orderId)
    {
        var order = orders.GetById(orderId.Trim());
        if (order is null)
        {
            return $"No order found with ID {orderId}.";
        }

        var delivery = order.DeliveryDate is null ? "no delivery date yet" : $"delivery date {order.DeliveryDate:dd MMM yyyy}";
        return $"Order {order.OrderId}: {order.Product}, status {order.Status}, {delivery}.";
    }

    [Description("Lists all orders for a customer, found by the customer's email address.")]
    public string GetOrdersForCustomer(
        [Description("The customer's email address")] string email)
    {
        var list = orders.GetByCustomerEmail(email.Trim());
        if (list.Count == 0)
        {
            return $"No orders found for {email}.";
        }

        return string.Join("\n", list.Select(o => $"Order {o.OrderId}: {o.Product}, status {o.Status}"));
    }
}
