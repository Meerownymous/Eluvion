using Tonga.Enumerable;

namespace Orders.Tests.Readme;

/// <summary>Titles of all runs that the given test sources picture.</summary>
public sealed class PicturedTitles(IEnumerable<string> sources) : EnumerableEnvelope<string>(
    new CapturedTexts("""\.Pictured\("([^"]+)"\)""", sources)
);
