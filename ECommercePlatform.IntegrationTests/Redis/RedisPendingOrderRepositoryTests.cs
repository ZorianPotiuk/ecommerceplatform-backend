using ECommercePlatform.Core.Enums;
using ECommercePlatform.Core.Interfaces;
using ECommercePlatform.Core.PersistenceModels.PendingOrders;
using ECommercePlatform.IntegrationTests.Fixtures;
using Microsoft.Extensions.DependencyInjection;

namespace ECommercePlatform.IntegrationTests.Redis;

public sealed class RedisPendingOrderRepositoryTests : IClassFixture<IntegrationTestFixture>
{
    private readonly IntegrationTestFixture _fixture;

    public RedisPendingOrderRepositoryTests(IntegrationTestFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    public void PendingOrderRepository_ShouldResolveFromDi()
    {
        using var scope = _fixture.CreateScope();

        var repository = scope.ServiceProvider.GetRequiredService<IPendingOrderRepository>();

        Assert.NotNull(repository);
    }

    [Fact]
    public async Task SetPendingAsync_ShouldSavePendingOrder()
    {
        using var scope = _fixture.CreateScope();

        var repository = scope.ServiceProvider.GetRequiredService<IPendingOrderRepository>();
        var pendingOrder = CreatePendingOrder();

        var result = await repository.SetPendingAsync(pendingOrder, CancellationToken.None);

        Assert.True(result.IsSuccess);

        await repository.DeletePendingAsync(pendingOrder.UserId, pendingOrder.Payment.PaymentToken, CancellationToken.None);
    }

    [Fact]
    public async Task GetByUserIdAsync_ShouldReturnPendingOrder_WhenOrderExists()
    {
        using var scope = _fixture.CreateScope();

        var repository = scope.ServiceProvider.GetRequiredService<IPendingOrderRepository>();
        var pendingOrder = CreatePendingOrder();

        await repository.SetPendingAsync(pendingOrder, CancellationToken.None);

        var result = await repository.GetByUserIdAsync(pendingOrder.UserId, CancellationToken.None);

        Assert.NotNull(result);
        Assert.Equal(pendingOrder.OrderId, result.OrderId);
        Assert.Equal(pendingOrder.UserId, result.UserId);
        Assert.Equal(pendingOrder.Payment.PaymentToken, result.Payment.PaymentToken);

        await repository.DeletePendingAsync(pendingOrder.UserId, pendingOrder.Payment.PaymentToken, CancellationToken.None);
    }

    [Fact]
    public async Task GetByPaymentTokenAsync_ShouldReturnPendingOrder_WhenTokenMappingExists()
    {
        using var scope = _fixture.CreateScope();

        var repository = scope.ServiceProvider.GetRequiredService<IPendingOrderRepository>();
        var pendingOrder = CreatePendingOrder();

        await repository.SetPendingAsync(pendingOrder, CancellationToken.None);

        var result = await repository.GetByPaymentTokenAsync(pendingOrder.Payment.PaymentToken, CancellationToken.None);

        Assert.NotNull(result);
        Assert.Equal(pendingOrder.OrderId, result.OrderId);
        Assert.Equal(pendingOrder.UserId, result.UserId);

        await repository.DeletePendingAsync(pendingOrder.UserId, pendingOrder.Payment.PaymentToken, CancellationToken.None);
    }

    [Fact]
    public async Task DeletePendingAsync_ShouldRemovePendingOrderAndTokenMapping()
    {
        using var scope = _fixture.CreateScope();

        var repository = scope.ServiceProvider.GetRequiredService<IPendingOrderRepository>();
        var pendingOrder = CreatePendingOrder();

        await repository.SetPendingAsync(pendingOrder, CancellationToken.None);

        var deleteResult = await repository.DeletePendingAsync(
            pendingOrder.UserId,
            pendingOrder.Payment.PaymentToken,
            CancellationToken.None);

        Assert.True(deleteResult.IsSuccess);

        var byUserId = await repository.GetByUserIdAsync(pendingOrder.UserId, CancellationToken.None);
        var byToken = await repository.GetByPaymentTokenAsync(pendingOrder.Payment.PaymentToken, CancellationToken.None);

        Assert.Null(byUserId);
        Assert.Null(byToken);
    }

    private static PendingOrderJson CreatePendingOrder()
    {
        var productId = Guid.NewGuid();

        return new PendingOrderJson
        {
            OrderId = Guid.NewGuid(),
            UserId = Guid.NewGuid(),
            Payment = new PendingOrderPaymentJson
            {
                PaymentProvider = PaymentProvider.FakeProvider,
                PaymentToken = $"payment-token-{Guid.NewGuid():N}",
                PaymentUrl = "https://fake-payment-provider.test/pay",
                Currency = "USD"
            },
            Items =
            [
                new PendingOrderItemJson
                {
                    ProductId = productId,
                    ProductName = "Test product",
                    UnitPrice = 100m,
                    Quantity = 2
                }
            ],
            Delivery = new PendingOrderDeliveryJson
            {
                DeliveryMethod = DeliveryMethod.Courier,
                RecipientName = "John Doe",
                RecipientPhoneNumber = "+48123456789",
                DeliveryPrice = 20m,
                EstimatedDeliveryDateUtc = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(3)),
                Address = new PendingOrderAddressJson
                {
                    Country = "Poland",
                    City = "Warsaw",
                    Street = "Mlodizy",
                    PostalCode = "00-001",
                    Region = "Mazowieckie",
                    Apartment = "5",
                    AdditionalInfo = "Integration test address"
                }
            },
            FinalPrice = 220m
        };
    }
}