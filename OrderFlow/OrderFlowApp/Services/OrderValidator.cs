using OrderFlow.Models;

namespace OrderFlow.Services;

// wlasny delegat
public delegate bool ValidationRule(Order order, out string errorMessage);

public class OrderValidator
{
    private readonly List<ValidationRule> _rules = new();

    private readonly List<Func<Order, bool>> _funcRules = new();

    public OrderValidator()
    {
        _rules.Add(HasItems);
        _rules.Add(ValidQuantity);
        _rules.Add(NotFutureDate);
        _rules.Add(NotCancelled);
        _rules.Add(MaxAmount);

        _funcRules.Add(o => o.TotalAmount < 10000);
    }

    public bool HasItems(Order order)
    {
        return order.Items is { Count: > 0 };
    }

    public bool HasValidQuantities(Order order)
    {
        return order.Items is not null && order.Items.All(i => i.Quantity > 0);
    }

    public bool IsNotFutureDate(Order order)
    {
        return order.OrderDate <= DateTime.UtcNow;
    }

    public bool IsNotCancelled(Order order)
    {
        return order.Status != OrderStatus.Cancelled;
    }

    public bool HasAmountUnderLimit(Order order)
    {
        return order.TotalAmount <= 5000;
    }

    public bool ValidateAll(Order order)
    {
        return GetValidationErrors(order).Count == 0;
    }

    public List<string> GetValidationErrors(Order order)
    {
        var errors = new List<string>();

        foreach (var rule in _rules)
        {
            if (!rule(order, out string error))
                errors.Add(error);
        }

        foreach (var rule in _funcRules)
        {
            if (!rule(order))
                errors.Add("Lambda rule failed");
        }

        return errors;
    }

    // =====================
    // NAMED METHODS
    // =====================

    private bool HasItems(Order order, out string error)
    {
        if (order.Items is null || order.Items.Count == 0)
        {
            error = "Order has no items";
            return false;
        }

        error = string.Empty;
        return true;
    }

    private bool ValidQuantity(Order order, out string error)
    {
        if (order.Items is null || order.Items.Any(i => i.Quantity <= 0))
        {
            error = "Invalid quantity (<=0)";
            return false;
        }

        error = string.Empty;
        return true;
    }

    private bool NotFutureDate(Order order, out string error)
    {
        if (order.OrderDate > DateTime.UtcNow)
        {
            error = "Order date cannot be in the future";
            return false;
        }

        error = string.Empty;
        return true;
    }

    private bool NotCancelled(Order order, out string error)
    {
        if (order.Status == OrderStatus.Cancelled)
        {
            error = "Order is cancelled";
            return false;
        }

        error = string.Empty;
        return true;
    }

    private bool MaxAmount(Order order, out string error)
    {
        if (order.TotalAmount > 5000)
        {
            error = "Order exceeds max amount (5000)";
            return false;
        }

        error = string.Empty;
        return true;
    }
}