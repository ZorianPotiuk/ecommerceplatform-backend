using ECommercePlatform.Core.Primitives;
using ECommercePlatform.DbAccess.Entities.Auxiliary;

namespace ECommercePlatform.DbAccess.Mappings;

public static class DimensionsMappings
{
    public static DimensionsEntity ToEntity(this Dimensions model)
    {
        return new DimensionsEntity
        {
            Length = checked((int)model.Length),
            Width = checked((int)model.Width),
            Height = checked((int)model.Height)
        };
    }

    public static Dimensions ToDomain(this DimensionsEntity entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        return new Dimensions(
            length: (uint)entity.Length,
            width: (uint)entity.Width,
            height: (uint)entity.Height);
    }
}
