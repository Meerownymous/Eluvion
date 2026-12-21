namespace SocialNetwork.Tests.StandIn;

/// <summary>Reads a day of January 2026 as a moment: <c>3.AtNoon()</c>.</summary>
public static class DaySmarts
{
    /// <summary>Noon on this day of January 2026, in UTC.</summary>
    public static DateTime AtNoon(this int day) => new(2026, 1, day, 12, 0, 0, DateTimeKind.Utc);
}
