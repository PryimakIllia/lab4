
using OrderFlow.Models;
using OrderFlow.Services;
using System;
using System.Collections.Generic;

public class OrderValidatorTests
{
    // =========================
    // HELPER
    // =========================
    private Order CreateValidOrder()
    {
        return new Order
        {
            CustomerId = 1,
            OrderDate = DateTime.UtcNow,
            Status = OrderStatus.New,
            Items = new List<OrderItem>
            {
                new OrderItem { ProductId = 1, Quantity = 1 }
            }
        };
    }

    // =========================
    // 1. Order must have items
    // =========================
    [Fact]
    public void Validate_OrderWithoutItems_ReturnsFalse()
    {
        // Arrange
        var validator = new OrderValidator();
        var order = CreateValidOrder();
        order.Items.Clear();

        // Act
        var result = validator.HasItems(order);

        // Assert
        Assert.False(result);
    }

    // =========================
    // 2. Quantity > 0
    // =========================
    [Fact]
    public void Validate_ItemWithZeroQuantity_ReturnsFalse()
    {
        // Arrange
        var validator = new OrderValidator();
        var order = CreateValidOrder();
        order.Items[0].Quantity = 0;

        // Act
        var result = validator.HasValidQuantities(order);

        // Assert
        Assert.False(result);
    }

    // =========================
    // 3. Date not in future
    // =========================
    [Fact]
    public void Validate_FutureDate_ReturnsFalse()
    {
        // Arrange
        var validator = new OrderValidator();
        var order = CreateValidOrder();
        order.OrderDate = DateTime.UtcNow.AddDays(1);

        // Act
        var result = validator.IsNotFutureDate(order);

        // Assert
        Assert.False(result);
    }

    // =========================
    // 4. Status not cancelled
    // =========================
    [Fact]
    public void Validate_CancelledOrder_ReturnsFalse()
    {
        // Arrange
        var validator = new OrderValidator();
        var order = CreateValidOrder();
        order.Status = OrderStatus.Cancelled;

        // Act
        var result = validator.IsNotCancelled(order);

        // Assert
        Assert.False(result);
    }

    // =========================
    // 5. Max amount must not exceed limit
    // =========================
    [Fact]
    public void Validate_AmountOverLimit_ReturnsFalse()
    {
        // Arrange
        var validator = new OrderValidator();
        var order = CreateValidOrder();
        order.Items = new List<OrderItem>
        {
            new OrderItem { ProductId = 1, Quantity = 10, UnitPrice = 1000m }
        };

        // Act
        var result = validator.HasAmountUnderLimit(order);

        // Assert
        Assert.False(result);
    }

    // =========================
    // 6. ValidateAll - many errors
    // =========================
    [Fact]
    public void ValidateAll_MultipleErrors_ReturnsFalse()
    {
        // Arrange
        var validator = new OrderValidator();
        var order = new Order
        {
            CustomerId = 1,
            OrderDate = DateTime.UtcNow.AddDays(2),
            Status = OrderStatus.Cancelled,
            Items = new List<OrderItem>(),
        };

        // Act
        var result = validator.ValidateAll(order);

        // Assert
        Assert.False(result);
        Assert.Contains("Order has no items", validator.GetValidationErrors(order));
        Assert.Contains("Order date cannot be in the future", validator.GetValidationErrors(order));
        Assert.Contains("Order is cancelled", validator.GetValidationErrors(order));
        Assert.Contains("Lambda rule failed", validator.GetValidationErrors(order));
    }

    // =========================
    // 7. THEORY (status combinations)
    // =========================
    [Theory]
    [InlineData(OrderStatus.New, true)]
    [InlineData(OrderStatus.Completed, true)]
    [InlineData(OrderStatus.Cancelled, false)]
    public void Validate_StatusCheck_WithDifferentStatuses(OrderStatus status, bool expected)
    {
        // Arrange
        var validator = new OrderValidator();
        var order = CreateValidOrder();
        order.Status = status;

        // Act
        var result = validator.IsNotCancelled(order);

        // Assert
        Assert.Equal(expected, result);
    }
}