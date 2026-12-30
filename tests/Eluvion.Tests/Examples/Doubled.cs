using Eluvion.Craft;

namespace Eluvion.Tests.Examples;

/// <summary>Craft that doubles a number.</summary>
public sealed class Doubled() : CraftEnvelope<int, int>(number => number * 2)
{ }
