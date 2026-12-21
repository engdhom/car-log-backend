using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace CarLog.Infrastructure.Persistence.Converters;

/// <summary>
/// Marks nullable <see cref="DateTime"/> values read from the database as UTC.
/// </summary>
internal sealed class UtcNullableDateTimeConverter() : ValueConverter<DateTime?, DateTime?>(
    value => value,
    value => value.HasValue ? DateTime.SpecifyKind(value.Value, DateTimeKind.Utc) : value);
