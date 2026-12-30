using Tonga.Scalar;

namespace Apia.StandIn;

/// <summary>Noon in UTC on a day in January 2026.</summary>
public sealed class JanuaryNoon(int day) : ScalarEnvelope<DateTime>(
    () => new DateTime(2026, 1, day, 12, 0, 0, DateTimeKind.Utc)
);
