using System.Collections;
using Microsoft.CodeAnalysis;

namespace Eluvion.Tests.Examples;

/// <summary>Assemblies that this process runs on, including xunit.</summary>
public sealed class PlatformReferences : IEnumerable<MetadataReference>
{
    public IEnumerator<MetadataReference> GetEnumerator() =>
        $"{AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")}"
            .Split(Path.PathSeparator)
            .Select(path => MetadataReference.CreateFromFile(path))
            .GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
