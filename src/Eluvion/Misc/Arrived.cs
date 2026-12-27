using Tonga.Scalar;

namespace Eluvion.Misc;

/// <summary>The value a third party handed over, or a <see cref="NullArrivedException"/> where none came.</summary>
// The function calls a third party, which may answer null.
#pragma warning disable STRICT1026
public sealed class Arrived<TValue>(Func<TValue?> value) : ScalarEnvelope<TValue>(() =>
#pragma warning restore STRICT1026
{
    var taken = value();
    // A third party may answer null, as System.Text.Json does for the JSON literal null.
#pragma warning disable STRICT1016
    if (taken is null)
#pragma warning restore STRICT1016
        throw new NullArrivedException(typeof(TValue));
    return taken;
}) where TValue : notnull;
