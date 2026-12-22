using Eluvion.Seed;
using Tonga.Enumerable;

namespace Eluvion.Pictures.Tests;

/// <summary>The CraftSwitch that the named use case runs its refusals in, as its class and its interface, written with what each is of.</summary>
public sealed class WrittenSwitch(string useCase, string source) : SeedEnvelope<IEnumerable<string?>>(
    new AsSeed<IEnumerable<string?>>(async () =>
        (
            await new DrawnShapes(useCase, source)
                .Yield()
        ).AsArray()
            .AsFiltered(shape => (string?)shape?[0] == "CraftSwitch")
            .SelectMany(shape =>
                Enumerable.Range(7, 2)
                    .AsMapped(at => (string?)shape?[at])
            )
    )
);
