using Tonga.Enumerable;
using Tonga.IO;
using Tonga.Text;

namespace Eluvion.Pictures.Tool;

/// <summary>Text of each resource embedded in the given folder of this class's assembly.</summary>
public sealed class ResourceTexts(string folder) : EnumerableEnvelope<string>(() =>
    typeof(ResourceTexts).Assembly
        .GetManifestResourceNames()
        .AsMapped(name => name[$"{typeof(ResourceTexts).Assembly.GetName().Name}.".Length..])
        .AsFiltered(name => name.StartsWith($"{folder}."))
        .AsMapped(name =>
            new Resource(name, typeof(ResourceTexts))
                .AsText()
                .Str()
        )
);
