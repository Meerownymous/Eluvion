using Eluvion.Fact;

namespace Orders.Tests.Readme;

/// <summary>Whether a block of code stands in one of the sources, its whitespace aside.</summary>
public sealed class StandsInSources(IEnumerable<string> sources) : FactEnvelope<string>(
    block =>
        sources.Any(source =>
            new TokenSpacedText(source)
                .Str()
                .Contains(
                    new TokenSpacedText(block)
                        .Str()
                )
        ),
    nameof(StandsInSources)
);
