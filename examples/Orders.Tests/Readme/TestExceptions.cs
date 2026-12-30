using Tonga.Enumerable;

namespace Orders.Tests.Readme;

/// <summary>Names of the exceptions that the given test sources create.</summary>
public sealed class TestExceptions(IEnumerable<string> sources) : EnumerableEnvelope<string>(
    new CapturedTexts("""new (\w+Exception)\(""", sources)
);
