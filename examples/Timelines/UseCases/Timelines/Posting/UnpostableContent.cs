using Apia.Memory.Branch.Commit;
using Eluvion.Craft;
using OneOf;
using Timelines.UseCases.Posts;

namespace Timelines.UseCases.Timelines.Posting;

/// <summary>Unacceptable, where the kind is a photo or the content is not what it remembers: a web address for a link, words otherwise.</summary>
public sealed class UnpostableContent()
    : CaseEnvelope<Post, OneOf<Post, NoSuchTimeline, Unacceptable, Stale>>(
        post => !Postable(post),
        post =>
            new Unacceptable(
                Reason(post)
            )
    )
{
    /// <summary>Why the content is not what the kind remembers, in the words of the one who posts.</summary>
    private static string Reason(Post post) =>
        post.Kind switch
        {
            PostKind.Link => $"A link needs a web address, and \"{post.Content}\" is none.",
            PostKind.Photo => "A photo comes with its picture, so it is posted through photo posting.",
            _ => $"A {post.Kind.ToString().ToLowerInvariant()} needs some words."
        };

    /// <summary>Whether the content is what the kind remembers.</summary>
    private static bool Postable(Post post) =>
        post.Kind switch
        {
            PostKind.Link => Uri.TryCreate(post.Content, UriKind.Absolute, out var address)
                && address.Scheme is "http" or "https",
            PostKind.Photo => false,
            _ => !string.IsNullOrWhiteSpace(post.Content)
        };
}
