using ECommercePlatform.Core.Enums;
using ECommercePlatform.Core.Interfaces;
using ECommercePlatform.Core.Models;
using ECommercePlatform.Core.Primitives;
using ECommercePlatform.Core.ValueObjects;
using ECommercePlatform.IntegrationTests.Fixtures;
using Microsoft.Extensions.DependencyInjection;

namespace ECommercePlatform.IntegrationTests.OrderTransactions;

public class OrderCreateTransactions
{
    private readonly IntegrationTestFixture _fixture = new();
    
    private static readonly Guid ProductId = Guid.Parse("11111111-1111-1111-1111-111111111111");
    
    private static readonly Guid UserId = Guid.Parse("22222222-2222-2222-2222-222222222222");
    
    [Fact]
    public async Task FinalizeOrderAsync_ShouldCreateOrderAndDecreaseProductStocks()
    {
        using var scope = _fixture.CreateScope();
        
        // Arrange
        var ct = CancellationToken.None;
        
        await SeedProductIfNotExistsAsync(scope, ct);
        await SeedUserIfNotExistsAsync(scope, ct);

        var productRepository = scope.ServiceProvider.GetRequiredService<IProductRepository>();
        var finalization = scope.ServiceProvider.GetRequiredService<IAtomicOrderFinalization>();

        var product = await productRepository.GetByIdAsync(ProductId, ct);
        
        Assert.NotNull(product);

        var initialStocks = product!.Stocks;

        var orderId = Guid.NewGuid();
        var userId = UserId;

        var itemSnapshotResult = ItemSnapshot.Create(orderId, product, quantity: 2);

        Assert.True(itemSnapshotResult.IsSuccess);

        var itemSnapshots = new[] { itemSnapshotResult.Value };

        var paymentSnapshotResult = PaymentInfoSnapshot.Create(
            paymentProvider: PaymentProvider.FakeProvider, 
            transactionId: $"test_tx_{Guid.NewGuid():N}",
            paidAtUtc: DateTime.UtcNow,
            currency: "USD");
        
        Assert.True(paymentSnapshotResult.IsSuccess);
        
        var phoneResult = PhoneNumber.Create("+380501234567");
        
        Assert.True(phoneResult.IsSuccess);
        
        var pickupPointCodeResult = PickupPointCode.Create("TEST_PICKUP_001");
        
        Assert.True(pickupPointCodeResult.IsSuccess);

        var deliverySnapshotResult = DeliveryInfoSnapshot.Create(
            deliveryMethod: DeliveryMethod.ParcelLocker,
            recipientName: "TestUser",
            recipientPhoneNumber: phoneResult.Value,
            deliveryPrice: 50m,
            estimatedDeliveryDateUtc: DateOnly.FromDateTime(DateTime.UtcNow.AddDays(3)),
            address: null,
            pickupPointCode: pickupPointCodeResult.Value);

        Assert.True(deliverySnapshotResult.IsSuccess);
        
        var finalPrice = itemSnapshots.Sum(i => i.TotalPrice) + deliverySnapshotResult.Value.DeliveryPrice;
        
        var orderResult = Order.Create(
            id: orderId,
            userId: userId,
            itemsSnapshots: itemSnapshots,
            finalPrice: finalPrice,
            creationTime: DateTime.UtcNow,
            status: OrderStatus.Paid,
            deliverySnapshot: deliverySnapshotResult.Value,
            paymentSnapshot: paymentSnapshotResult.Value);

        Assert.True(orderResult.IsSuccess);

        // Act
        var result = await finalization.FinalizeOrderAsync(orderResult.Value, ct);

        // Assert
        Assert.True(result.IsSuccess);

        var updatedProduct = await productRepository.GetByIdAsync(ProductId, ct);

        Assert.NotNull(updatedProduct);
        Assert.Equal(initialStocks - 2, updatedProduct!.Stocks);
    }
    
    [Fact]
public async Task FinalizeOrderAsync_ShouldRollback_WhenProductStocksWouldBecomeNegative()
{
    using var scope = _fixture.CreateScope();
        
    // Arrange
    var ct = CancellationToken.None;
        
    await SeedProductIfNotExistsAsync(scope, ct);
    await SeedUserIfNotExistsAsync(scope, ct);

    var productRepository = scope.ServiceProvider.GetRequiredService<IProductRepository>();
    var finalization = scope.ServiceProvider.GetRequiredService<IAtomicOrderFinalization>();

    var product = await productRepository.GetByIdAsync(ProductId, ct);

    Assert.NotNull(product);

    var orderId = Guid.NewGuid();

    var itemSnapshotResult = ItemSnapshot.Create(
        orderId: orderId,
        product: product!,
        quantity: 11);

    Assert.True(itemSnapshotResult.IsSuccess);

    var itemSnapshots = new[] { itemSnapshotResult.Value };

    var phoneResult = PhoneNumber.Create("+380501234567");
    Assert.True(phoneResult.IsSuccess);

    var pickupPointCodeResult = PickupPointCode.Create("TEST_PICKUP_001");
    Assert.True(pickupPointCodeResult.IsSuccess);

    var deliverySnapshotResult = DeliveryInfoSnapshot.Create(
        deliveryMethod: DeliveryMethod.ParcelLocker,
        recipientName: "TestUser",
        recipientPhoneNumber: phoneResult.Value,
        deliveryPrice: 50m,
        estimatedDeliveryDateUtc: DateOnly.FromDateTime(DateTime.UtcNow.AddDays(3)),
        address: null,
        pickupPointCode: pickupPointCodeResult.Value);

    Assert.True(deliverySnapshotResult.IsSuccess);

    var paymentSnapshotResult = PaymentInfoSnapshot.Create(
        paymentProvider: PaymentProvider.FakeProvider,
        transactionId: $"test_tx_{Guid.NewGuid():N}",
        paidAtUtc: DateTime.UtcNow,
        currency: "USD");

    Assert.True(paymentSnapshotResult.IsSuccess);

    var finalPrice = itemSnapshots.Sum(i => i.TotalPrice) + deliverySnapshotResult.Value.DeliveryPrice;

    var orderResult = Order.Create(
        id: orderId,
        userId: UserId,
        itemsSnapshots: itemSnapshots,
        finalPrice: finalPrice,
        creationTime: DateTime.UtcNow,
        status: OrderStatus.Paid,
        deliverySnapshot: deliverySnapshotResult.Value,
        paymentSnapshot: paymentSnapshotResult.Value);

    Assert.True(orderResult.IsSuccess);

    // Act
    var result = await finalization.FinalizeOrderAsync(orderResult.Value, ct);

    // Assert
    Assert.True(result.IsFailure);

    var updatedProduct = await productRepository.GetByIdAsync(ProductId, ct);

    Assert.NotNull(updatedProduct);
    Assert.Equal(10, updatedProduct!.Stocks);
}
    
    private async Task SeedProductIfNotExistsAsync(IServiceScope scope, CancellationToken ct = default)
    {
        var productRepository = scope.ServiceProvider.GetRequiredService<IProductRepository>();

        var existingProduct = await productRepository.GetByIdAsync(ProductId, ct);
        
        if (existingProduct is null)
        {
            var productResult = Product.Create(
                id: ProductId,
                name: "Transaction_Product",
                description: "Test product for integration tests",
                stocks: 10,
                productCategory: Category.GeneralProduct,
                price: 100m,
                weightGrams: 500,
                dimensions: new Dimensions(length: 100, width: 100, height: 30),
                imageUrl: null);

            Assert.True(productResult.IsSuccess);

            await productRepository.CreateAsync(productResult.Value, ct);
        }
        else
        {
            var updated = await productRepository.UpdateStocksAsync(ProductId, 10, ct);

            Assert.True(updated);
        }
       
    }
    
    private async Task SeedUserIfNotExistsAsync(IServiceScope scope, CancellationToken ct = default)
    {
        var userRepository = scope.ServiceProvider.GetRequiredService<IUserRepository>();
        
        var existingUser = await userRepository.GetByIdAsync(UserId, ct);

        if (existingUser is not null)
            return;

        var phoneResult = PhoneNumber.Create("+380991112234");

        Assert.True(phoneResult.IsSuccess);

        var userResult = User.Create(
            id: UserId,
            name: "integrationUser",
            surname: "integrationUser",
            email: "test.integration@example.com",
            passwordHash: "temporary_test_password_hash",
            userRole: Role.Customer,
            isActive: true,
            phoneNumber: phoneResult.Value,
            deliveryAddress: null);

        Assert.True(userResult.IsSuccess);

        await userRepository.AddAsync(userResult.Value, ct);
    }
    
}