using System.Text.Json;
using CSharpFunctionalExtensions;
using ECommercePlatform.Core.Interfaces;
using ECommercePlatform.Core.PersistenceModels.PendingOrders;
using StackExchange.Redis;

namespace ECommercePlatform.DbAccess.Redis.Repositories;

public sealed class RedisPendingOrderRepository : IPendingOrderRepository
{
    private readonly IDatabase _database;

    private readonly TimeSpan PendingOrderTtl = TimeSpan.FromMinutes(15);
    
    public RedisPendingOrderRepository(IConnectionMultiplexer connectionMultiplexer)
    {
        _database = connectionMultiplexer.GetDatabase();
    }
    
    public async Task<PendingOrderJson?> GetByUserIdAsync(Guid userId, CancellationToken ct)
    {
        var orderKey = PendingOrderKey(userId);

        var rawPendingOrder = await _database.StringGetAsync(orderKey);

        if (!rawPendingOrder.HasValue) 
            return null;
        
        try
        {
            return JsonSerializer.Deserialize<PendingOrderJson>(rawPendingOrder.ToString());
        }
        catch (JsonException)
        {
            return null;
        }
    }

    public async Task<PendingOrderJson?> GetByPaymentTokenAsync(string paymentToken, CancellationToken ct)
    {
        var tokenKey = PaymentTokenKey(paymentToken);

        var rawUserId = await _database.StringGetAsync(tokenKey);

        return Guid.TryParse(rawUserId.ToString(),out var userId) 
            ? await GetByUserIdAsync(userId, ct)
            : null;
    }

    public async Task<Result> SetPendingAsync(PendingOrderJson pendingOrder, CancellationToken ct)
    {
        var json = JsonSerializer.Serialize(pendingOrder);

        var orderKey = PendingOrderKey(pendingOrder.UserId);
        var tokenKey = PaymentTokenKey(pendingOrder.Payment.PaymentToken);

        var batch = _database.CreateBatch();

        var orderSetTask = batch.StringSetAsync(orderKey, json, PendingOrderTtl);
        var tokenSetTask = batch.StringSetAsync(tokenKey, pendingOrder.UserId.ToString(), PendingOrderTtl);

        batch.Execute();

        var orderSet = await orderSetTask;
        var tokenSet = await tokenSetTask;

        if (orderSet && tokenSet)
            return Result.Success();

        await DeletePendingAsync(pendingOrder.UserId,pendingOrder.Payment.PaymentToken,ct);
        
        return Result.Failure("Failed to save pending order state in Redis.");
    }

    public async Task<Result> DeletePendingAsync(Guid userId,string paymentToken, CancellationToken ct)
    {
        var keys = new RedisKey[]
        {
            PendingOrderKey(userId),
            PaymentTokenKey(paymentToken)
        };

        await _database.KeyDeleteAsync(keys);

        return Result.Success();
    }
    
    private static string PendingOrderKey(Guid userId)
    {
        return $"pending-order:user:{userId:N}";
    }

    private static string PaymentTokenKey(string paymentToken)
    {
        return $"pending-order-token:{paymentToken}";
    }
}