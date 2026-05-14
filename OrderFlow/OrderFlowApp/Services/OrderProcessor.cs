using OrderFlow.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace OrderFlow.Services
{
    public class OrderProcessor
    {
        private readonly List<Order> _orders;

        public OrderProcessor()
            : this(new List<Order>())
        {
        }
        



        public OrderProcessor(List<Order> orders)
        {
            _orders = orders ?? new List<Order>();
        }

        // =============================
        // Predicate — filtrowanie
        // =============================
        public List<Order> Filter(Predicate<Order> predicate)
        {
            return _orders.FindAll(predicate);
        }

        // =========================================================
        // ✅ ДОПОВНЕННЯ ПІД ТВОЇ ТЕСТИ (IMPORTANT)
        // =========================================================

        // для тесту: processor.FilterOrders(...)
        public List<Order> FilterOrders(List<Order> orders, Predicate<Order> predicate)
{
    return orders.FindAll(predicate);
}

        // для тесту: processor.CalculateTotalQuantity(...)
        public int CalculateTotalQuantity(List<Order> orders)
{
    return orders.Sum(o => o.Items.Sum(i => i.Quantity));
}

        // =============================
        // Action — wykonanie akcji
        // =============================
        public void Apply(Action<Order> action)
        {
            foreach (var order in _orders)
                action(order);
        }

        // =============================
        // Func — projekcja
        // =============================
        public List<T> Map<T>(Func<Order, T> selector)
        {
            return _orders.Select(selector).ToList();
        }

        // =============================
        // Agregacja
        // =============================
        public decimal Aggregate(Func<IEnumerable<Order>, decimal> aggregator)
        {
            return aggregator(_orders);
        }

        // =============================
        // Łańcuch: filtruj; sortuj; weź top N; wypisz
        // =============================
        public void ProcessTopOrders(
            Predicate<Order> filter,
            Func<Order, decimal> keySelector,
            int topN,
            Action<Order> action)
        {
            _orders
                .FindAll(filter)
                .OrderByDescending(keySelector)
                .Take(topN)
                .ToList()
                .ForEach(action);
        }
    }
}