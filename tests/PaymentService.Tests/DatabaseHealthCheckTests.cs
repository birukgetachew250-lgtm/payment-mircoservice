using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using PaymentService.Data;
using PaymentService.HealthChecks;
using Xunit;

namespace PaymentService.Tests;

public class DatabaseHealthCheckTests
{
    [Fact]
    public async Task CheckHealthAsync_Returns_Healthy_When_Db_CanConnect()
    {
        var options = new DbContextOptionsBuilder<PaymentDbContext>()
            .UseInMemoryDatabase(databaseName: "health_test_db")
            .Options;

        await using var db = new PaymentDbContext(options);

        // Ensure the database has been created (InMemory provider)
        await db.Database.EnsureCreatedAsync();

        var check = new DatabaseHealthCheck(db);
        var result = await check.CheckHealthAsync(new HealthCheckContext());

        Assert.Equal(HealthStatus.Healthy, result.Status);
    }
}
