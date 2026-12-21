namespace CarLog.Application.Tests.Support;

/// <summary>A clock that stays at a set time until a test moves it.</summary>
internal sealed class FixedTimeProvider(DateTime utcNow) : TimeProvider
{
    public DateTime UtcNow { get; private set; } = utcNow;

    public override DateTimeOffset GetUtcNow() => new(UtcNow, TimeSpan.Zero);

    public void Advance(TimeSpan duration) => UtcNow += duration;
}
