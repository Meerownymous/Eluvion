using Eluvion.Misc;
using Eluvion.Pictures.Tool;
using Eluvion.Seed;

namespace Eluvion.Pictures.Tests;

/// <summary>The one picture written into the given folder.</summary>
public sealed class WrittenPicture(string folder) : SeedEnvelope<Picture>(
    new AsSeed<Picture>(() =>
        new DeserializedScalar<Picture>(
            File.ReadAllText(
                Directory.GetFiles(folder)
                    .Single()
            )
        ).Value()
    )
);
