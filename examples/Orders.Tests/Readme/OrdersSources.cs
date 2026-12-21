using Tonga.Enumerable;

namespace Orders.Tests.Readme;

/// <summary>
/// The C# files of Orders and its tests, every line trimmed.
/// </summary>
public sealed class OrdersSources() : EnumerableEnvelope<string>(() =>
    typeof(OrdersSources).Assembly
        .GetManifestResourceNames()
        .Where(name => name.EndsWith(".cs"))
        .Select(name =>
            new LineTrimmedText(
                new EmbeddedText(name)
                    .Str()
            ).Str()
        )
);
