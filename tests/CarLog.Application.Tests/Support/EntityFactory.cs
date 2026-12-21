using System.Reflection;
using CarLog.Domain.Common;

namespace CarLog.Application.Tests.Support;

/// <summary>
/// Builds entities whose values the domain only sets through the database (CreatedAt, reference data).
/// </summary>
internal static class EntityFactory
{
    /// <summary>Creates an entity through its private constructor.</summary>
    public static TEntity Create<TEntity>() where TEntity : class =>
        (TEntity)Activator.CreateInstance(typeof(TEntity), nonPublic: true)!;

    /// <summary>Sets a property with a private setter, looking in the base types too.</summary>
    public static TEntity With<TEntity>(this TEntity entity, string propertyName, object? value) where TEntity : class
    {
        for (var type = entity.GetType(); type is not null; type = type.BaseType)
        {
            var property = type.GetProperty(propertyName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly);
            if (property is not null)
            {
                property.SetValue(entity, value);

                return entity;
            }
        }

        throw new InvalidOperationException($"{entity.GetType().Name} has no property {propertyName}.");
    }

    /// <summary>Sets the creation time that the database would set.</summary>
    public static TEntity CreatedAt<TEntity>(this TEntity entity, DateTime createdAt) where TEntity : BaseEntity =>
        entity.With(nameof(BaseEntity.CreatedAt), createdAt);
}
