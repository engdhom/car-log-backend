using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace CarLog.Infrastructure.Persistence.Converters;

/// <summary>
/// Marks <see cref="DateTime"/> values read from the database as UTC.
/// </summary>
internal sealed class UtcDateTimeConverter() : ValueConverter<DateTime, DateTime>(
    value => value,
    value => DateTime.SpecifyKind(value, DateTimeKind.Utc));
