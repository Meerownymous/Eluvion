using Tonga.Scalar;

namespace Eluvion.Misc;

/// <summary>
/// The value a third party handed over, once it is certain to be there.
/// This is the only place in the library that looks for null: Eluvion's own objects
/// are built so that null cannot occur, so everything inside takes a value as given.
/// </summary>
public sealed class ArrivedScalar<TValue>(Func<TValue?> value) : ScalarEnvelope<TValue>(() =>
{
    var taken = value();
    if (taken is null)
        throw new NullArrivedException(typeof(TValue));
    return taken;
}) where TValue : notnull;
