using Apia.Memory.Branch.Commit;
using Eluvion.Seed;
using OneOf;
using Timelines.UseCases.Posts;

namespace Timelines.UseCases.Timelines.Posting;

/// <summary>
/// Unacceptable, where the content is not what the kind remembers: a web address for a link, some words for a place
/// or a text. A photo, which comes with a picture, is never postable here.
/// </summary>
public sealed class UnpostableContent(TimelinePosting.Wish wish)
    : CaseEnvelope<OneOf<Post, NoSuchTimeline, Unacceptable, Stale>>(
        () => !Postable(wish),
        new Unacceptable($"A {wish.Kind} cannot be remembered from \"{wish.Content}\".")
    )
{
    /// <summary>Whether the content is what the kind remembers.</summary>
    private static bool Postable(TimelinePosting.Wish wish) =>
        wish.Kind switch
        {
            PostKind.Link => Uri.TryCreate(wish.Content, UriKind.Absolute, out var address)
                && address.Scheme is "http" or "https",
            PostKind.Photo => false,
            _ => !string.IsNullOrWhiteSpace(wish.Content)
        };
}
