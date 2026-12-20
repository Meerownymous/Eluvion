using Eluvion.Trigger;

namespace Eluvion.Tests.Examples;

/// <summary>A trigger that writes a line into the given list.</summary>
public sealed class WrittenLine(IList<string> lines, string line) : TriggerEnvelope(() => lines.Add(line))
{ }
