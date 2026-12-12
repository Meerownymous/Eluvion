namespace SocialNetwork.Tests.StandIn;

/// <summary>Noon on a day of January 2026, in UTC.</summary>
public static class Noon
{
    public static DateTime On(int day) => new(2026, 1, day, 12, 0, 0, DateTimeKind.Utc);
}
