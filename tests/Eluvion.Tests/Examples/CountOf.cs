using Eluvion.Craft;

namespace Eluvion.Tests.Examples;

/// <summary>Craft that counts the values it gets.</summary>
public sealed class CountOf<T>() : CraftEnvelope<IEnumerable<T>, int>(values => values.Count())
{ }
