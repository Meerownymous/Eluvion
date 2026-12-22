using Eluvion.Seed;

namespace Eluvion.Pictures.Tests;

/// <summary>A new folder under the temp path of the system, by its full name.</summary>
public sealed class TempFolder() : SeedEnvelope<string>(
    new AsSeed<string>(() =>
        Directory.CreateDirectory(
            Path.Combine(Path.GetTempPath(), "eluvion-pictures-" + Guid.NewGuid())
        ).FullName
    )
);
