using ECommercePlatform.Core.Models;
using ECommercePlatform.Core.PersistenceModels.PendingOrders;

namespace ECommercePlatform.Core.Interfaces;

public interface IItemsRehydrationService
{
    ItemSnapshot[] RehydrateFromJson(PendingOrderJson pendingOrderJson);
}