using Eluvion.Pictures.Tool;
using Eluvion.Seed;
using Microsoft.CodeAnalysis;
using Tonga.Enumerable;

namespace Eluvion.Pictures.Tests;

/// <summary>The CraftSwitch that the named use case runs its refusals in, as its class and its interface, written with what each is of.</summary>
public sealed class WrittenSwitch(string useCase, IEnumerable<SyntaxTree> sources, IEnumerable<SyntaxTree> eluvion) : SeedEnvelope<IEnumerable<string?>>(
    new AsSeed<IEnumerable<string?>>(async () =>
        (
            await new DrawnShapes(useCase, sources, eluvion)
                .Yield()
        ).AsArray()
            .AsFiltered(shape => (string?)shape?[0] == "CraftSwitch")
            .SelectMany(shape =>
                Enumerable.Range(7, 2)
                    .AsMapped(at => (string?)shape?[at])
            )
    )
)
{
    /// <summary>The CraftSwitch that the named use case of the given source runs its refusals in, compiled without Eluvion.</summary>
    public WrittenSwitch(string useCase, string source) : this(
        useCase,
        new ParsedSources([source]),
        []
    )
    { }
}
