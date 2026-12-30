using Tonga.Enumerable;

namespace Eluvion.Pictures.Tool;

/// <summary>Picture as the run of a use case, cut where the first of the given use cases yielded or threw.</summary>
public sealed class Stretched(Picture picture, IEnumerable<string> useCases) : EnumerableEnvelope<Picture>(
    picture.Passages
        .Select((passage, at) => (passage, at))
        .Where(end => EndsUseCase(end.passage, useCases))
        .Take(1)
        .Select(end => RunUpTo(picture, end.at))
)
{
    private static bool EndsUseCase(PicturedPassage passage, IEnumerable<string> useCases) =>
        useCases.Contains(passage.Step) && passage.Deed is "Yielded" or "Threw";

    private static Picture RunUpTo(Picture picture, int end)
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
