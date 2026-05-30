using ECommercePlatform.Core.Interfaces;
using ECommercePlatform.IntegrationTests.Fixtures;
using Microsoft.Extensions.DependencyInjection;

namespace ECommercePlatform.IntegrationTests.OrderTransactions;

public class DependencyInjectionSmokeTests
{
    private readonly IntegrationTestFixture _fixture = new();

    [Fact]
    public void Can_resolve_atomic_order_finalization()
    {
        using var scope = _fixture.CreateScope();

        var finalization = scope.ServiceProvider.GetRequiredService<IAtomicOrderFinalization>();

        Assert.NotNull(finalization);
    }
}