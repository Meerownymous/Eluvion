using System;

namespace Eluvion.Snippers.Boilerplate;

/// <summary>Fact that holds if the given function returns true.</summary>
public abstract class FactEnvelope(Func<bool> holds) : IFact
{
    public FactEnvelope(IFact inner) : this(inner.Holds) { }

    public bool Holds() => holds();
}
