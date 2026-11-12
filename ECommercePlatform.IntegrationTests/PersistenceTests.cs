using ECommercePlatform.Core.Enums;
using ECommercePlatform.Core.Interfaces;
using ECommercePlatform.Core.Models;
using ECommercePlatform.Core.ValueObjects;
using ECommercePlatform.DbAccess;
using ECommercePlatform.DbAccess.Entities.Main;
using ECommercePlatform.IntegrationTests.Fixtures;
using ECommercePlatform.UnitTests;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using StackExchange.Redis;

using Role = ECommercePlatform.Core.Enums.Role;
using Order = ECommercePlatform.Core.Models.Order;

namespace ECommercePlatform.IntegrationTests;
public class PersistenceTests : IClassFixture<IntegrationTestFixture>
{
    private readonly IntegrationTestFixture fixture;
    public PersistenceTests(IntegrationTestFixture fixture) => this.fixture = fixture;
    private async Task<(Product Product, Guid UserId)> Seed(int stock = 10)
    {
        using var scope = fixture.CreateScope();

        var p = TestData.Product(stock); 
        var uid = Guid.NewGuid();

        await scope.ServiceProvider.GetRequiredService<IProductRepository>().CreateAsync(p, default);

        var u = User.Create(uid, "Test", "Customer", $"test-{uid:N}@example.com", "test-only-hash", Role.Customer, true, PhoneNumber.Create("+48123456789").Value, null).Value;
        
        await scope.ServiceProvider.GetRequiredService<IUserRepository>().AddAsync(u, default);

        return (p, uid);
    }

    private static Order MakeOrder(Product p, Guid uid, int qty, string? tx = null, OrderStatus status = OrderStatus.DeliveryConfirmationPending)
    {
        var id = Guid.NewGuid(); 
        var items = new[] { ItemSnapshot.Create(id, p, qty).Value };
        
        return Order.Create(id, uid, items, p.Price * qty + 20m, DateTime.UtcNow.AddSeconds(-1), status, TestData.Delivery(),
            
            PaymentInfoSnapshot.Create(PaymentProvider.FakeProvider, tx ?? "tx_" + Guid.NewGuid().ToString("N"), DateTime.UtcNow, "PLN").Value).Value;
    }

    private async Task<bool> Write(Order order)
    {
        using var scope = fixture.CreateScope();

        return (await scope.ServiceProvider.GetRequiredService<IAtomicOrderFinalization>().FinalizeOrderAsync(order, default)).IsSuccess;
    }

    [Fact] public async Task Duplicate_transaction_rolls_back_second_order_items_and_stock()
    {
        var (p, uid) = await Seed(); 
        var tx = "tx_" + Guid.NewGuid().ToString("N");
        var first = MakeOrder(p, uid, 2, tx); 
        var second = MakeOrder(p, uid, 2, tx);

        Assert.True(await Write(first)); Assert.False(await Write(second));

        using var scope = fixture.CreateScope(); 
        var db = scope.ServiceProvider.GetRequiredService<ECommerceStorePostgreDbContext>();

        Assert.Equal(8, await db.Set<ProductEntity>().Where(x => x.Id == p.Id).Select(x => x.Stocks).SingleAsync());
        Assert.Equal(1, await db.Set<OrderEntity>().CountAsync(x => x.TransactionId == tx));
        Assert.False(await db.Set<OrderEntity>().AnyAsync(x => x.Id == second.Id));
        Assert.False(await db.Set<ItemSnapshotEntity>().AnyAsync(x => x.OrderId == second.Id));
    }

    [Fact] public async Task Failure_of_one_item_rolls_back_every_stock_change()
    {
        var (a, uid) = await Seed(10); 
        var (b, _) = await Seed(1); 
        var id = Guid.NewGuid();
        var o = Order.Create(id, uid, [ItemSnapshot.Create(id, a, 2).Value, ItemSnapshot.Create(id, b, 2).Value], 420m,
            DateTime.UtcNow.AddSeconds(-1), OrderStatus.DeliveryConfirmationPending,
            TestData.Delivery(), TestData.Order().PaymentSnapshot).Value;
        Assert.False(await Write(o));
        
        using var scope = fixture.CreateScope(); 
        var db = scope.ServiceProvider.GetRequiredService<ECommerceStorePostgreDbContext>();
        
        Assert.Equal(10, await db.Set<ProductEntity>().Where(x => x.Id == a.Id).Select(x => x.Stocks).SingleAsync());
        Assert.Equal(1, await db.Set<ProductEntity>().Where(x => x.Id == b.Id).Select(x => x.Stocks).SingleAsync());
        Assert.False(await db.Set<OrderEntity>().AnyAsync(x => x.Id == id));
        Assert.False(await db.Set<ItemSnapshotEntity>().AnyAsync(x => x.OrderId == id));
    }

    [Fact] public async Task Order_is_visible_only_to_its_owner()
    {
        var (p, uid) = await Seed(); 
        var o = MakeOrder(p, uid, 1); 

        Assert.True(await Write(o));

        using var scope = fixture.CreateScope(); 

        var repo = scope.ServiceProvider.GetRequiredService<IOrderRepository>();

        Assert.NotNull(await repo.GetByIdAndUserIdAsync(o.Id, uid));
        Assert.Null(await repo.GetByIdAndUserIdAsync(o.Id, Guid.NewGuid()));
    }

    [Fact] public async Task State_transitions_require_current_status_and_owner()
    {
        var (p, uid) = await Seed(); 
        var o = MakeOrder(p, uid, 1); Assert.True(await Write(o));

        using var scope = fixture.CreateScope(); 
        var repo = scope.ServiceProvider.GetRequiredService<IOrderRepository>();

        Assert.False(await repo.StartDeliveryAsync(o.Id));
        Assert.True(await repo.UpdateConfirmationDeliveryAsync(o.Id, DateTime.UtcNow.AddDays(3)));
        Assert.False(await repo.UpdateConfirmationDeliveryAsync(o.Id, DateTime.UtcNow.AddDays(3)));
        Assert.True(await repo.StartDeliveryAsync(o.Id)); Assert.False(await repo.StartDeliveryAsync(o.Id));
        Assert.False(await repo.ConfirmCompletedByUserAsync(o.Id, Guid.NewGuid()));
        Assert.True(await repo.ConfirmCompletedByUserAsync(o.Id, uid)); Assert.False(await repo.ConfirmCompletedByUserAsync(o.Id, uid));

        using var verify = fixture.CreateScope();

        Assert.Equal(OrderStatus.Completed, (await verify.ServiceProvider.GetRequiredService<IOrderRepository>().GetByIdAsync(o.Id))!.Status);
    }

    [Fact] public async Task Expired_reservation_stops_reducing_availability_before_cleanup()
    {
        var (p, _) = await Seed(); var id = Guid.NewGuid();
        using var scope = fixture.CreateScope(); 
        var repo = scope.ServiceProvider.GetRequiredService<IProductReservationRepository>();
        var db = scope.ServiceProvider.GetRequiredService<ECommerceStorePostgreDbContext>();
        var before = DateTime.UtcNow;

        await repo.CreateAsync([ItemSnapshot.Create(id, p, 2).Value]);
        var row = await db.Set<ProductReservationEntity>().AsNoTracking().SingleAsync(x => x.OrderId == id);
        Assert.InRange(row.ExpiresAtUtc, before.AddMinutes(15), DateTime.UtcNow.AddMinutes(15));
        Assert.Equal(2, (await repo.GetActiveByProductIdsAsync([p.Id]))[p.Id]);

        // Test-only time setup: no fifteen-minute sleep and no production clock change.

        await db.Set<ProductReservationEntity>().Where(x => x.OrderId == id).ExecuteUpdateAsync(s => s.SetProperty(x => x.ExpiresAtUtc, DateTime.UtcNow.AddSeconds(-1)));

        Assert.False((await repo.GetActiveByProductIdsAsync([p.Id])).ContainsKey(p.Id));
        Assert.True(await db.Set<ProductReservationEntity>().AnyAsync(x => x.OrderId == id));

        await repo.DeleteExpiredAsync();

        Assert.False(await db.Set<ProductReservationEntity>().AnyAsync(x => x.OrderId == id));
    }

    [Fact] public async Task Redis_has_fifteen_minute_ttl_on_both_keys_and_honors_expiry()
    {
        using var scope = fixture.CreateScope(); 
        var repo = scope.ServiceProvider.GetRequiredService<IPendingOrderRepository>();
        
        var db = scope.ServiceProvider.GetRequiredService<IConnectionMultiplexer>().GetDatabase();
        var state = TestData.Pending(TestData.Order());

        RedisKey key = $"pending-order:user:{state.UserId:N}"; 
        RedisKey token = $"pending-order-token:{state.Payment.PaymentToken}";

        try
        {
            Assert.True((await repo.SetPendingAsync(state, default)).IsSuccess);
            foreach (var k in new[] { key, token })
            {
                var ttl = await db.KeyTimeToLiveAsync(k); Assert.NotNull(ttl);
                Assert.InRange(ttl.Value.TotalSeconds, 840, 900);
            }
            // Accelerate expiry only for this test's random keys.
            await db.KeyExpireAsync(key, DateTime.UtcNow.AddSeconds(-1));
            await db.KeyExpireAsync(token, DateTime.UtcNow.AddSeconds(-1));
            Assert.Null(await repo.GetByUserIdAsync(state.UserId, default));
            Assert.Null(await repo.GetByPaymentTokenAsync(state.Payment.PaymentToken, default));
        }
        finally 
        { 
            await repo.DeletePendingAsync(state.UserId, state.Payment.PaymentToken, default); 
        }
    }

    [Fact] public async Task Malformed_redis_json_returns_no_pending_order()
    {
        using var scope = fixture.CreateScope(); 
        var repo = scope.ServiceProvider.GetRequiredService<IPendingOrderRepository>();
        
        var db = scope.ServiceProvider.GetRequiredService<IConnectionMultiplexer>().GetDatabase(); 
        var uid = Guid.NewGuid();
       
        RedisKey key = $"pending-order:user:{uid:N}";
        try 
        { 
            await db.StringSetAsync(key, "not-json", TimeSpan.FromMinutes(1)); Assert.Null(await repo.GetByUserIdAsync(uid, default)); 
        }
        finally 
        { 
            await db.KeyDeleteAsync(key); 
        }
    }
}
