using Apia.Memory.Branch.Commit;
using Eluvion.Seed;
using OneOf;
using Timelines.UseCases.Tags;

namespace Timelines.UseCases.Posts.Tagging;

/// <summary>Unacceptable, where the wish names no label.</summary>
public sealed class UnlabelledTag(PostTagging.Wish wish)
    : CaseEnvelope<OneOf<Tag, NoSuchPost, Unacceptable, Stale>>(
        () => string.IsNullOrWhiteSpace(wish.Label),
        new Unacceptable("A tag needs a label.")
    );
