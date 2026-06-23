namespace ECommercePlatform.Core.Enums;

public enum OrderStatus
{
    Validation = 0,
    Paid = 1,         
    InDelivery = 2,   
    Completed = 3,    
    Cancelled = 4,
    DeliveryConfirmationPending = 5
}