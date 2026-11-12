using CSharpFunctionalExtensions;
using ECommercePlatform.Core.Contracts.Providers.Delivery;
using ECommercePlatform.Core.Contracts.Providers.Payment;
using ECommercePlatform.Core.Interfaces;
using ECommercePlatform.Core.Interfaces.Providers;
using ECommercePlatform.Core.Models;
using ECommercePlatform.Core.PersistenceModels.PendingOrders;
using ECommercePlatform.Logic.Services.Orders;
using ECommercePlatform.Logic;
using ECommercePlatform.Logic.Dtos;
using ECommercePlatform.Logic.Enums;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
namespace ECommercePlatform.UnitTests;
public class FinalizationTests
{
    private sealed class Harness : IDisposable
    {
        internal readonly Mock<IPendingOrderRepository> Pending = new();
        internal readonly Mock<IProductReservationRepository> Reservations = new();
        internal readonly Mock<IAtomicOrderFinalization> Atomic = new();
        internal readonly Mock<IOrderRepository> Orders = new();
        internal readonly Mock<IDeliveryProvider> Delivery = new();
        internal readonly Mock<IFailedOrderFinalizationsRepository> Incidents = new();
        internal readonly Mock<IItemsRehydrationService> Items = new();
        internal readonly Order Order = TestData.Order();
        internal readonly PendingOrderJson State;
        internal readonly PaymentCallbackRequest Callback;
        internal readonly ServiceProvider Services;
        internal IPaymentFinalizationFacade Facade => Services.GetRequiredService<IPaymentFinalizationFacade>();
        internal OrderService Service => new(Mock.Of<ICheckoutFacade>(), Pending.Object, Reservations.Object,
            Incidents.Object, Facade, Orders.Object, Delivery.Object, NullLogger<OrderService>.Instance);
        internal Harness()
        {
            State = TestData.Pending(Order);
            Callback = new(State.Payment.PaymentToken, Order.PaymentSnapshot.TransactionId, DateTime.UtcNow, "FakeProvider", "PLN");
            Pending.Setup(x => x.GetByPaymentTokenAsync(Callback.PaymentToken, It.IsAny<CancellationToken>())).ReturnsAsync(State);
            Pending.Setup(x => x.DeletePendingAsync(State.UserId, Callback.PaymentToken, It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
            Reservations.Setup(x => x.DeleteByOrderIdAsync(State.OrderId, It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
            Incidents.Setup(x => x.AddAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
            Items.Setup(x => x.RehydrateFromJson(State)).Returns(Order.ItemsSnapshots.ToArray());
            Atomic.Setup(x => x.FinalizeOrderAsync(It.IsAny<Order>(), It.IsAny<CancellationToken>())).ReturnsAsync(Result.Success());
            Orders.Setup(x => x.GetByIdAsync(Order.Id, It.IsAny<CancellationToken>())).ReturnsAsync(Order);
            Orders.Setup(x => x.UpdateConfirmationDeliveryAsync(Order.Id, It.IsAny<DateTime?>(), It.IsAny<CancellationToken>())).ReturnsAsync(true);
            Delivery.Setup(x => x.ConfirmDelivery(It.IsAny<DeliveryConfirmationRequest>(), It.IsAny<CancellationToken>())).ReturnsAsync(Result.Success(new DeliveryConfirmationResponse(true, "delivery-test", DateTime.UtcNow.AddDays(3), null, null)));
            var services = new ServiceCollection(); services.AddLogging(); services.ApplicationInjection();
            services.AddSingleton(Pending.Object); services.AddSingleton(Reservations.Object); services.AddSingleton(Atomic.Object);
            services.AddSingleton(Orders.Object); services.AddSingleton(Delivery.Object); services.AddSingleton(Incidents.Object); services.AddSingleton(Items.Object);
            Services = services.BuildServiceProvider();
        }
        internal void NoCleanup()
        {
            Reservations.Verify(x => x.DeleteByOrderIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()), Times.Never);
            Pending.Verify(x => x.DeletePendingAsync(It.IsAny<Guid>(), It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
        }
        public void Dispose() => Services.Dispose();
    }
    [Fact] public async Task Successful_finalization_writes_order_confirms_delivery_and_cleans_state()
    {
        using var h = new Harness(); 
        await h.Facade.FinalizePaymentAsync(h.Callback, default);
        h.Atomic.Verify(x => x.FinalizeOrderAsync(It.Is<Order>(o => o.Id == h.Order.Id && o.FinalPrice == 220m), It.IsAny<CancellationToken>()), Times.Once);
        h.Orders.Verify(x => x.UpdateConfirmationDeliveryAsync(h.Order.Id, It.IsAny<DateTime?>(), It.IsAny<CancellationToken>()), Times.Once);
        h.Pending.Verify(x => x.DeletePendingAsync(h.State.UserId, h.Callback.PaymentToken, It.IsAny<CancellationToken>()), Times.Once);
        h.Reservations.Verify(x => x.DeleteByOrderIdAsync(h.Order.Id, It.IsAny<CancellationToken>()), Times.Once);
        h.Incidents.Verify(x => x.AddAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
    }
    [Fact] public async Task Failed_order_write_records_available_data_and_does_not_clean_pending()
    {
        using var h = new Harness();
        h.Atomic.Setup(x => x.FinalizeOrderAsync(It.IsAny<Order>(), It.IsAny<CancellationToken>())).ReturnsAsync(Result.Failure("forced persistence failure"));
        await h.Facade.FinalizePaymentAsync(h.Callback, default);
        h.Incidents.Verify(x => x.AddAsync(It.Is<string>(s => s.Contains(h.Order.Id.ToString())), It.Is<string>(s => s.Contains(h.Callback.TransactionId) && s.Contains("forced persistence failure")), It.IsAny<CancellationToken>()), Times.Once);
        h.Delivery.Verify(x => x.ConfirmDelivery(It.IsAny<DeliveryConfirmationRequest>(), It.IsAny<CancellationToken>()), Times.Never); h.NoCleanup();
    }
    [Fact] public async Task Missing_pending_state_attempts_incident_without_writing_order()
    {
        using var h = new Harness();
        h.Pending.Setup(x => x.GetByPaymentTokenAsync(h.Callback.PaymentToken, It.IsAny<CancellationToken>())).ReturnsAsync((PendingOrderJson?)null);
        await h.Facade.FinalizePaymentAsync(h.Callback, default);
        h.Atomic.Verify(x => x.FinalizeOrderAsync(It.IsAny<Order>(), It.IsAny<CancellationToken>()), Times.Never);
        h.Incidents.Verify(x => x.AddAsync(It.IsAny<string>(), It.Is<string>(s => s.Contains(h.Callback.TransactionId)), It.IsAny<CancellationToken>()), Times.Once); h.NoCleanup();
    }
    [Theory] [InlineData(false)] [InlineData(true)]
    public async Task Delivery_unavailable_or_rejected_keeps_pending_status_but_cleans_checkout(bool rejected)
    {
        using var h = new Harness();
        var response = rejected ? Result.Success(new DeliveryConfirmationResponse(false, null, null, "test-reject", "Rejected")) : Result.Failure<DeliveryConfirmationResponse>("unavailable");
        h.Delivery.Setup(x => x.ConfirmDelivery(It.IsAny<DeliveryConfirmationRequest>(), It.IsAny<CancellationToken>())).ReturnsAsync(response);
        await h.Facade.FinalizePaymentAsync(h.Callback, default);
        h.Atomic.Verify(x => x.FinalizeOrderAsync(It.Is<Order>(o => o.Status == ECommercePlatform.Core.Enums.OrderStatus.DeliveryConfirmationPending), It.IsAny<CancellationToken>()), Times.Once);
        h.Orders.Verify(x => x.UpdateConfirmationDeliveryAsync(It.IsAny<Guid>(), It.IsAny<DateTime?>(), It.IsAny<CancellationToken>()), Times.Never);
        h.Reservations.Verify(x => x.DeleteByOrderIdAsync(h.Order.Id, It.IsAny<CancellationToken>()), Times.Once);
        h.Pending.Verify(x => x.DeletePendingAsync(h.State.UserId, h.Callback.PaymentToken, It.IsAny<CancellationToken>()), Times.Once);
        h.Incidents.Verify(x => x.AddAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
    }
    [Fact] public async Task Repeated_callback_after_cleanup_does_not_write_second_order_and_attempts_incident()
    {
        using var h = new Harness();
        h.Pending.SetupSequence(x => x.GetByPaymentTokenAsync(h.Callback.PaymentToken, It.IsAny<CancellationToken>())).ReturnsAsync(h.State).ReturnsAsync((PendingOrderJson?)null);
        await h.Facade.FinalizePaymentAsync(h.Callback, default); await h.Facade.FinalizePaymentAsync(h.Callback, default);
        h.Atomic.Verify(x => x.FinalizeOrderAsync(It.IsAny<Order>(), It.IsAny<CancellationToken>()), Times.Once);
        h.Incidents.Verify(x => x.AddAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Once);
    }
    [Theory] [InlineData("success", ResultStatus.SuccessNoContent)] [InlineData("unavailable", ResultStatus.ServiceUnavailable)] [InlineData("rejected", ResultStatus.ValidationError)] [InlineData("update-failed", ResultStatus.ServerError)]
    public async Task Retry_delivery_has_expected_result_without_repeating_finalization(string mode, ResultStatus status)
    {
        using var h = new Harness();
        if (mode == "unavailable") h.Delivery.Setup(x => x.ConfirmDelivery(It.IsAny<DeliveryConfirmationRequest>(), It.IsAny<CancellationToken>())).ReturnsAsync(Result.Failure<DeliveryConfirmationResponse>("unavailable"));
        if (mode == "rejected") h.Delivery.Setup(x => x.ConfirmDelivery(It.IsAny<DeliveryConfirmationRequest>(), It.IsAny<CancellationToken>())).ReturnsAsync(Result.Success(new DeliveryConfirmationResponse(false, null, null, "test", "Rejected")));
        if (mode == "update-failed") h.Orders.Setup(x => x.UpdateConfirmationDeliveryAsync(h.Order.Id, It.IsAny<DateTime?>(), It.IsAny<CancellationToken>())).ReturnsAsync(false);
        var result = await h.Service.RetryDeliveryConfirmation(new IdDto(h.Order.Id), default);
        Assert.Equal(status, result.Status);
        h.Atomic.Verify(x => x.FinalizeOrderAsync(It.IsAny<Order>(), It.IsAny<CancellationToken>()), Times.Never);
        h.Incidents.Verify(x => x.AddAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never); h.NoCleanup();
    }
    [Fact] public async Task Retry_missing_order_returns_not_found()
    {
        using var h = new Harness(); h.Orders.Setup(x => x.GetByIdAsync(h.Order.Id, It.IsAny<CancellationToken>())).ReturnsAsync((Order?)null);
        Assert.Equal(ResultStatus.NotFound, (await h.Service.RetryDeliveryConfirmation(new IdDto(h.Order.Id), default)).Status);
        h.Delivery.Verify(x => x.ConfirmDelivery(It.IsAny<DeliveryConfirmationRequest>(), It.IsAny<CancellationToken>()), Times.Never);
    }
    [Fact] public async Task Retry_paid_order_returns_conflict()
    {
        using var h = new Harness(); h.Orders.Setup(x => x.GetByIdAsync(h.Order.Id, It.IsAny<CancellationToken>())).ReturnsAsync(TestData.Order(ECommercePlatform.Core.Enums.OrderStatus.Paid));
        Assert.Equal(ResultStatus.Conflict, (await h.Service.RetryDeliveryConfirmation(new IdDto(h.Order.Id), default)).Status);
        h.Delivery.Verify(x => x.ConfirmDelivery(It.IsAny<DeliveryConfirmationRequest>(), It.IsAny<CancellationToken>()), Times.Never);
    }
}
