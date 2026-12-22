using Eluvion.Pictures.Tool;
using Eluvion.Seed;
using Microsoft.CodeAnalysis;

namespace Eluvion.Pictures.Tests;

/// <summary>The chain of the named use case, read from the given sources with the docs they hold.</summary>
public sealed class ReadChain(string useCase, IEnumerable<SyntaxTree> sources) : SeedEnvelope<Chain>(
    new AsSeed<Chain>(() =>
        new UseCaseChains(
            new SourceCompilation("App", sources)
                .Value()
        )[useCase]
    )
)
{
    /// <summary>The chain of the named use case, read from the given source with the docs it holds.</summary>
    public ReadChain(string useCase, string source) : this(
        useCase,
        new ParsedSources([source])
    )
    { }
}
