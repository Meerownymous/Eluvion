using Eluvion.Craft;

namespace Eluvion.Tests.Examples;

/// <summary>A craft that hands on how many values it is given.</summary>
public sealed class CountOf<T>() : CraftEnvelope<IEnumerable<T>, int>(values => values.Count())
{ }
