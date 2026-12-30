using Eluvion.Fact;

namespace Eluvion.Tests.Examples;

/// <summary>Fact that holds for a number above a bound.</summary>
public sealed class Above(int bound) : FactEnvelope<int>(new AsFact<int>(number => number > bound, $"above {bound}"));
