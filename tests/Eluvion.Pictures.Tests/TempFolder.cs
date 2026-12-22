using Eluvion.Seed;
using Tonga.IO;

namespace Eluvion.Pictures.Tests;

/// <summary>A new folder under the temp path of the system, by its full name.</summary>
public sealed class TempFolder() : SeedEnvelope<string>(
    new AsSeed<string>(() =>
        new TempDirectory()
            .Value()
            .FullName
    )
);
