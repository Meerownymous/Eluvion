using System.Collections;

namespace Eluvion.Pictures.Tool;

/// <summary>
/// A picture as the picture of one run of a use case. A picture of a stretch of code knows only what the steps in it
/// did: its run is the run of the first of the given use cases that ends in it, or of the use case around it where
/// one makes it in its chain, and what that yielded or threw comes out. A picture that names its use case is taken as
/// it is.
/// </summary>
public sealed class Stretched(Picture picture, IReadOnlyDictionary<string, IReadOnlyCollection<string>> useCases) : IEnumerable<Picture>
{
    /// <summary>A picture of the runs of the given use cases, none of which makes another.</summary>
    public Stretched(Picture picture, IEnumerable<string> useCases)
        : this(
            picture,
            useCases.ToDictionary(useCase => useCase, IReadOnlyCollection<string> (_) => [])
        )
    { }

    /// <summary>The picture of the run; none where no use case ends in the stretch.</summary>
    public IEnumerable<Picture> Run() =>
        picture.UseCase.Length > 0
            ? [picture]
            : End()
                .Select(Ran);

    public IEnumerator<Picture> GetEnumerator() =>
        Run()
            .GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    // the passage the run ends in: the first that ends a use case, or a later one of the use case around it where one
    // makes it in its chain; none where no use case ends in the stretch
    private IEnumerable<int> End()
    {
        var passages = picture.Passages;
        var end = passages.ToList()
            .FindIndex(passage => Ends(passage, _ => true));
        for (var outer = end + 1; end >= 0 && outer < passages.Count; outer++)
            if (Ends(passages[outer], step => useCases[step].Contains(passages[end].Step)))
                end = outer;
        return end < 0 ? [] : [end];
    }

    // whether the passage ends one of the use cases the given fact holds for
    private bool Ends(PicturedPassage passage, Func<string, bool> of) =>
        useCases.ContainsKey(passage.Step) && of(passage.Step) && passage.Deed is "Yielded" or "Threw";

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
