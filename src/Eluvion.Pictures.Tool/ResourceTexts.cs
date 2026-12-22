using Tonga.Enumerable;
using Tonga.IO;
using Tonga.Text;

namespace Eluvion.Pictures.Tool;

/// <summary>The text of each resource that travels in the given folder of the assembly that a class is compiled into.</summary>
public sealed class ResourceTexts(string folder, Type assemblyClass) : EnumerableEnvelope<string>(() =>
    assemblyClass.Assembly
        .GetManifestResourceNames()
        .Select(name => name[$"{assemblyClass.Assembly.GetName().Name}.".Length..])
        .Where(name => name.StartsWith($"{folder}."))
        .Select(name =>
            new Resource(name, assemblyClass)
                .AsText()
                .Str()
        )
);
