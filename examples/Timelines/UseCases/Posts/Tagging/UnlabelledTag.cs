using Apia.Memory.Branch.Commit;
using Eluvion.Craft;
using OneOf;
using Timelines.UseCases.Tags;

namespace Timelines.UseCases.Posts.Tagging;

/// <summary>Unacceptable, where the tag has no label.</summary>
public sealed class UnlabelledTag()
    : CaseEnvelope<Tag, OneOf<Tag, NoSuchPost, Unacceptable, Stale>>(
        tag => string.IsNullOrWhiteSpace(tag.Label),
        _ => new Unacceptable("A tag needs a label.")
    );
