using Eluvion.Pictures.Tool;
using Eluvion.Seed;

namespace Eluvion.Pictures.Tests;

/// <summary>Picture of a stretch of code titled "Keeps the tag", with the given passages, each from a step in App.Tagging.</summary>
public sealed class StretchPicture(params (string Step, string Deed, string Value)[] passages) : SeedEnvelope<Picture>(
    new AsSeed<Picture>(() =>
        new Picture(
            "Keeps the tag",
            passages.Select(passage => new PicturedPassage(passage.Step, passage.Deed, passage.Value, $"App.Tagging.{passage.Step}"))
                .ToList()
        )
    )
);
