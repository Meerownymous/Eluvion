using Eluvion.Pictures.Tool;

namespace Eluvion.Pictures.Tests;

/// <summary>A picture of a stretch of code titled "Keeps the tag", of the given passages, each of a step of App.Tagging.</summary>
public sealed class Stretch(params (string Step, string Deed, string Value)[] passages)
{
    /// <summary>The picture, as a test writes it.</summary>
    public Picture Picture() =>
        new(
            "Keeps the tag",
            passages.Select(passage => new PicturedPassage(passage.Step, passage.Deed, passage.Value, $"App.Tagging.{passage.Step}"))
                .ToList()
        );
}
