using Tonga.Enumerable;

namespace Orders.Tests.Readme;

/// <summary>The names of the exceptions that the given sources of tests make.</summary>
public sealed class TestExceptions(IEnumerable<string> sources) : EnumerableEnvelope<string>(
    new CapturedTexts("""new (\w+Exception)\(""", sources)
);
