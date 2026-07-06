using ECommercePlatform.Core.Enums;
using ECommercePlatform.Core.Models;
using ECommercePlatform.Logic.Dtos;

namespace ECommercePlatform.Logic.Mappers;

public static class OrderMappings
{
    public static UserOrderDetailsDto ToUserOrderDetailsDto(Order order)
    {
        return new UserOrderDetailsDto(
            Id: order.Id,
            ItemsSnapshots: order.ItemsSnapshots,
            FinalPrice: order.FinalPrice,
            CreationTime: order.CreationTime,
            Status: order.Status,
            DeliveryInfoSnapshot: order.DeliveryInfoSnapshot);
    }
    
    public static EmployeeActiveOrderDto ToEmployeeActiveOrderDto(this Order order)
    {
        return new EmployeeActiveOrderDto(
            Id: order.Id,
            ItemsSnapshots: order.ItemsSnapshots,
            CreationTime: order.CreationTime,
            FinalPrice: order.FinalPrice,
            Currency:order.PaymentSnapshot.Currency,
            Status: order.Status,
            DeliveryInfoSnapshot: order.DeliveryInfoSnapshot);
    }

    public static AdminOrderListDto ToAdminOrderListDto(this Order order)
    {
        return new AdminOrderListDto(
            Id: order.Id,
            UserId: order.UserId,
            Status: order.Status,
            CreationTime: order.CreationTime,
            EstimatedDeliveryDateUtc: order.DeliveryInfoSnapshot.EstimatedDeliveryDateUtc,
            FinalPrice: order.FinalPrice,
            Currency: order.PaymentSnapshot.Currency);
    }

    public static AdminOrderDetailsDto ToAdminOrderDetailsDto(this Order order)
    {
        return new AdminOrderDetailsDto(
            Id: order.Id,
            UserId: order.UserId,
            ItemsSnapshots: order.ItemsSnapshots,
            FinalPrice: order.FinalPrice,
            CreationTime: order.CreationTime,
            Status: order.Status,
            DeliveryInfoSnapshot: order.DeliveryInfoSnapshot,
            PaymentInfoSnapshot: order.PaymentSnapshot);
    }
}