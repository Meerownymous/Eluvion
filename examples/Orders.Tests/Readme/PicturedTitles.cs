using Tonga.Enumerable;

namespace Orders.Tests.Readme;

/// <summary>The titles of the runs that the given sources of tests picture.</summary>
public sealed class PicturedTitles(IEnumerable<string> sources) : EnumerableEnvelope<string>(
    new CapturedTexts("""\.Pictured\("([^"]+)"\)""", sources)
);
