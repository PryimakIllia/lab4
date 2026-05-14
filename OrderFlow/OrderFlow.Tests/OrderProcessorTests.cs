
using OrderFlow.Models;
using OrderFlow.Services;
using System.Collections.Generic;
using System.Linq;


public class OrderProcessorTests
{
    private List<Order> GetOrders()
    {
        return new List<Order>
        {
            new Order
            {
                Status = OrderStatus.New,
                Items = new List<OrderItem>
                {
                    new OrderItem { Quantity = 2 }
                }
            },
            new Order
            {
                Status = OrderStatus.Completed,
                Items = new List<OrderItem>
                {
                    new OrderItem { Quantity = 3 }
                }
            }
        };
    }

    // =========================
    // 1. Filter with Predicate
    // =========================
    [Fact]
    public void GetOnlyNewOrders_ReturnsCorrectOrders()
    {
        // Arrange
        var processor = new OrderProcessor();
        var orders = GetOrders();

        // Act
        var result = processor.FilterOrders(orders, o => o.Status == OrderStatus.New);

        // Assert
        Assert.Single(result);
    }

    // =========================
    // 2. Sum quantities
    // =========================
    [Fact]
    public void CalculateTotalQuantity_ReturnsCorrectSum()
    {
        // Arrange
        var processor = new OrderProcessor();
        var orders = GetOrders();

        // Act
        var result = processor.CalculateTotalQuantity(orders);

        // Assert
        Assert.Equal(5, result);
    }
}