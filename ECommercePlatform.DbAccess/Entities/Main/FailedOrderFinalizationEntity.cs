namespace ECommercePlatform.DbAccess.Entities.Main;

public class FailedOrderFinalizationEntity
{
    public const string TableName = "FailedOrderFinalizations";
    public Guid Id { get; set; }
    public string PendingOrderJson { get; set; } = null!;
    public string FailureDetailsJson { get; set; } = null!;
}