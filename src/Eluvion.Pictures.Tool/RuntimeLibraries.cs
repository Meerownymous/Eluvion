using Eluvion.Misc;
using Microsoft.CodeAnalysis;
using Tonga.Enumerable;
using Tonga.Text;

namespace Eluvion.Pictures.Tool;

/// <summary>Libraries that .NET runs this process on, such as its own, Tonga and OneOf, but not those of Eluvion.</summary>
public sealed class RuntimeLibraries() : EnumerableEnvelope<MetadataReference>(() =>
    new Split(
        $"{new NoNull<object>(() => AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")).Value()}",
        $"{Path.PathSeparator}"
    ).AsFiltered(path =>
        !Path.GetFileName(path)
            .StartsWith("Eluvion")
    ).AsMapped(path => MetadataReference.CreateFromFile(path))
);
