using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using PaymentService.Data;
using PaymentService.Repositories;
using PaymentService.Services;
using Xunit;

namespace PaymentService.Tests;

public class RepositoryAndServiceSmokeTests
{
    [Fact]
    public async Task CreateAndGetPayment_Works_EndToEnd_InMemory()
    {
        var options = new DbContextOptionsBuilder<PaymentDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        await using var db = new PaymentDbContext(options);
        var repository = new PaymentRepository(db);
        var service = new PaymentDomainService(repository);

        var payment = new Payment
        {
            Amount = 12.34m,
            Currency = "USD",
            UserId = "user-1"
        };

        var created = await service.CreatePaymentAsync(payment);

        Assert.False(string.IsNullOrEmpty(created.Id));

        var fetched = await service.GetPaymentAsync(created.Id);

        Assert.NotNull(fetched);
        Assert.Equal(created.Id, fetched!.Id);
        Assert.Equal(created.Amount, fetched.Amount);
        Assert.Equal(created.Currency, fetched.Currency);
    }
}
