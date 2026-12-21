using System.Collections;

namespace Eluvion.Pictures.Tool;

/// <summary>The picture as the run of a use case, cut where one of the given use cases yielded or threw.</summary>
public sealed class Stretched(Picture picture, IEnumerable<string> useCases) : IEnumerable<Picture>
{
    public IEnumerator<Picture> GetEnumerator() =>
        picture.Passages
            .Select((passage, at) => (passage, at))
            .Where(end => Ends(end.passage))
            .Take(1)
            .Select(end => Ran(end.at))
            .GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    // whether the passage ends one of the use cases
    private bool Ends(PicturedPassage passage) =>
        useCases.Contains(passage.Step) && passage.Deed is "Yielded" or "Threw";

    // the run up to the passage it ends in; a step that threw is written as the name of what it threw and its message
    private Picture Ran(int end)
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
