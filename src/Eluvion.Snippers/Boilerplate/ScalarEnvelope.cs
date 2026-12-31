using System;

namespace Eluvion.Snippers.Boilerplate;

/// <summary>Value that comes from the given function.</summary>
public abstract class ScalarEnvelope<T>(Func<T> value) : IScalar<T>
{
    public ScalarEnvelope(IScalar<T> inner) : this(inner.Value) { }

    public T Value() => value();
}
