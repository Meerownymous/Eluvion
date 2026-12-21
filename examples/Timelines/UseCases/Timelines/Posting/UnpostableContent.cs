using Apia.Memory.Branch.Commit;
using Eluvion.Seed;
using OneOf;
using Timelines.UseCases.Posts;

namespace Timelines.UseCases.Timelines.Posting;

/// <summary>
/// Unacceptable, where the content is not what the kind remembers: a web address for a link, some words for a place
/// or a text.
/// </summary>
/// <remarks>A photo, which comes with a picture, is never postable here.</remarks>
public sealed class UnpostableContent(TimelinePosting.Wish wish)
    : CaseEnvelope<OneOf<Post, NoSuchTimeline, Unacceptable, Stale>>(
        () => !Postable(wish),
        new Unacceptable(
            Reason(wish)
        )
    )
{
    /// <summary>Why the content is not what the kind remembers, in the words of the one who posts.</summary>
    private static string Reason(TimelinePosting.Wish wish) =>
        wish.Kind switch
        {
            PostKind.Link => $"A link needs a web address, and \"{wish.Content}\" is none.",
            PostKind.Photo => "A photo comes with its picture, so it is posted through photo posting.",
            _ => $"A {wish.Kind.ToString().ToLowerInvariant()} needs some words."
        };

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
