using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace OrderFlow.Persistence;

public class OrderFlowContextFactory : IDesignTimeDbContextFactory<OrderFlowContext>
{
    public OrderFlowContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<OrderFlowContext>()
            .UseSqlite("Data Source=orderflow.db")
            .Options;

        return new OrderFlowContext(options);
    }
}