using Microsoft.CodeAnalysis;
using Tonga;
using Tonga.Enumerable;
using Tonga.Scalar;
using Tonga.Text;

namespace Eluvion.Pictures.Tests;

/// <summary>A compilation that throws at an error in its sources, save one about the Package or the Main that they lack on purpose.</summary>
public sealed class TypoRejectingCompilation(IScalar<Compilation> inner) : ScalarEnvelope<Compilation>(() =>
{
    var compiled = inner.Value();
    var typos = compiled.GetDiagnostics()
        .AsFiltered(found => found.Severity == DiagnosticSeverity.Error)
        // the compiler asks for a Main, and the sources of a use case have none
        .AsFiltered(error => error.Id != "CS5001")
        .AsMapped(error => $"{error}")
        .AsFiltered(error => !error.Contains("Package"))
        // the value behind a craft of the Package, which the compiler leaves open
        .AsFiltered(error => !error.Contains("ICraft<TNewSpawn, "))
        .ToList();
    return typos.Count == 0
        ? compiled
        : throw new InvalidOperationException(
            new Joined("\n", typos)
                .Str()
        );
});
