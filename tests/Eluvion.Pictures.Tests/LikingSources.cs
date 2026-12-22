using Eluvion.Pictures.Tool;
using Microsoft.CodeAnalysis;
using Tonga.Enumerable;

namespace Eluvion.Pictures.Tests;

/// <summary>The sources of a post liking, with an UnknownPost beside it and another one beside the comments, each with a doc.</summary>
public sealed class LikingSources() : EnumerableEnvelope<SyntaxTree>(
    new ParsedSources([COMMENTS, LIKING])
)
{
    private const string COMMENTS = """
        namespace Discussion.Comments;
        /// <summary>NoSuchPost, where no post is there to comment on.</summary>
        public sealed class UnknownPost(Guid id) : CaseEnvelope<OneOf<Post, NotFound>, OneOf<Comment, NoSuchPost>>(new Missing<Post>(), _ => new NoSuchPost());
        """;

    private const string LIKING = """
        namespace Discussion.Liking;
        /// <summary>NoSuchPost, where no post is there to like.</summary>
        public sealed class UnknownPost(IBranch branch, Guid id) : CaseEnvelope<OneOf<Like, NoSuchPost>>(() => true, () => new NoSuchPost());
        public sealed class PostLiking(Wish wish) : UseCaseEnvelope<OneOf<Like, NoSuchPost>>(wish.AsSeed().Craft(new WishAsLike()));
        """;
}
