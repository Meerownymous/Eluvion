using Tonga.Scalar;

namespace Eluvion.Misc;

/// <summary>The value a third party handed over, or a <see cref="NullArrivedException"/> where none came.</summary>
public sealed class ArrivedScalar<TValue>(Func<TValue?> value) : ScalarEnvelope<TValue>(() =>
{
    var taken = value();
    // A third party may answer null, as System.Text.Json does for the JSON literal null.
#pragma warning disable STRICT1016
    if (taken is null)
#pragma warning restore STRICT1016
        throw new NullArrivedException(typeof(TValue));
    return taken;
}) where TValue : notnull;
