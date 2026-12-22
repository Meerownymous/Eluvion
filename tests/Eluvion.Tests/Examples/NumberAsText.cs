using Eluvion.Craft;

namespace Eluvion.Tests.Examples;

/// <summary>A craft that writes the number it is given as text.</summary>
public sealed class NumberAsText() : CraftEnvelope<int, string>(number => $"{number}")
{ }
