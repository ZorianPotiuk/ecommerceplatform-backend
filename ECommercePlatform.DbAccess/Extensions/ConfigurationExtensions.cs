using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Globalization;
using System.Numerics;

namespace ECommercePlatform.DbAccess.Extensions;

internal static class ConfigurationExtensions
{
    public static TableBuilder<TEntity> HasIntRange<TEntity>(
        this TableBuilder<TEntity> table,
        string columnName, int min, int max) where TEntity : class
    {
        table.HasCheckConstraint(
            name: $"CK_{table.Name}_{columnName}_Range",
            sql: $"\"{columnName}\" >= {min} AND \"{columnName}\" <= {max}");

        return table;
    }

    public static TableBuilder<TEntity> HasMinValue<TEntity,TNumber>(
        this TableBuilder<TEntity> table,
        string columnName, TNumber minValue) 
        where TEntity : class
        where TNumber : INumber<TNumber>,IFormattable
    {
        string sqlValue = minValue.ToString(null, CultureInfo.InvariantCulture);

        table.HasCheckConstraint(
            name: $"CK_{table.Name}_{columnName}_MinValue",
            sql: $"\"{columnName}\" >= {sqlValue}");

        return table;
    }

    public static TableBuilder<TEntity> HasAllowedEnumValues<TEntity, TEnum>(
        this TableBuilder<TEntity> table, string columnName)
        where TEntity : class
        where TEnum : struct,Enum 
    {
        var validValues = string.Join(", ", Enum.GetValues<TEnum>().Select(e => Convert.ToInt32(e)));

        table.HasCheckConstraint($"CK_{table.Name}_{columnName}_Valid",
            $"\"{columnName}\" IN ({validValues})");

        return table;
    }
}
