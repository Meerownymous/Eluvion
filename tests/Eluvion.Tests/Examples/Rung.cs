using Eluvion.Trigger;

namespace Eluvion.Tests.Examples;

/// <summary>A trigger that writes the given line into the given list.</summary>
public sealed class Rung(IList<string> lines, string line) : TriggerEnvelope(() => lines.Add(line))
{ }
