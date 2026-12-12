using Eluvion.Craft;

namespace Eluvion.Tests.Examples;

/// <summary>A craft that hands on twice the number it is given.</summary>
public sealed class Doubled() : CraftEnvelope<int, int>(number => number * 2)
{ }
