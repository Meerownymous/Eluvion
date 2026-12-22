using Eluvion.Misc;
using Microsoft.CodeAnalysis;
using Tonga.Enumerable;
using Tonga.Text;

namespace Eluvion.Pictures.Tool;

/// <summary>The libraries that .NET runs this process on, such as its own, Tonga and OneOf; those of Eluvion are left out.</summary>
public sealed class RuntimeLibraries() : EnumerableEnvelope<MetadataReference>(() =>
    new Split(
        $"{new Arrived<object>(() => AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")).Value()}",
        $"{Path.PathSeparator}"
    )
        // Eluvion is compiled from its sources, and a class that stands in two libraries has no meaning
        .AsFiltered(path =>
            !Path.GetFileName(path)
                .StartsWith("Eluvion")
        ).AsMapped(path => MetadataReference.CreateFromFile(path))
);
