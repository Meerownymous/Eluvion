using Tonga.Enumerable;

namespace Eluvion.Pictures.Tool;

/// <summary>The picture as the run of a use case, cut where one of the given use cases yielded or threw.</summary>
public sealed class Stretched(Picture picture, IEnumerable<string> useCases) : EnumerableEnvelope<Picture>(
    picture.Passages
        .Select((passage, at) => (passage, at))
        .Where(end => Ends(end.passage, useCases))
        .Take(1)
        .Select(end => Ran(picture, end.at))
)
{
    // whether the passage ends one of the use cases
    private static bool Ends(PicturedPassage passage, IEnumerable<string> useCases) =>
        useCases.Contains(passage.Step) && passage.Deed is "Yielded" or "Threw";

    // the run up to the passage it ends in; a step that threw is written as the name of what it threw and its message
    private static Picture Ran(Picture picture, int end)
    {
        var last = picture.Passages[end];
        var run = picture with
        {
            UseCase = last.FullName.Length > 0 ? last.FullName : last.Step,
            Passages = picture.Passages.Take(end + 1)
                .ToList()
        };
        return last.Deed == "Threw"
            ? run with
            {
                Escaped = last.Value.Split(':')[0]
            }
            : run with
            {
                Result = last.Value
            };
    }
}
