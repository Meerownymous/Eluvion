using Tonga.Scalar;

namespace Apia.StandIn;

/// <summary>Noon on a day of January 2026, in UTC.</summary>
public sealed class JanuaryNoon(int day) : ScalarEnvelope<DateTime>(
    () => new DateTime(2026, 1, day, 12, 0, 0, DateTimeKind.Utc)
);
