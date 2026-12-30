using Eluvion.Craft;

namespace Eluvion.Tests.Examples;

/// <summary>Craft that turns a number into text.</summary>
public sealed class NumberAsText() : CraftEnvelope<int, string>(number => $"{number}")
{ }
