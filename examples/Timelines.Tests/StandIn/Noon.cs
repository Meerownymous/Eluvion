namespace Timelines.Tests.StandIn;

/// <summary>The moments the tests post at.</summary>
public static class Noon
{
    public static DateTime On(int day) => new(2026, 1, day, 12, 0, 0, DateTimeKind.Utc);
}
