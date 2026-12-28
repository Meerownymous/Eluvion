using Eluvion.Pictures.Tool;
using Microsoft.CodeAnalysis;
using Tonga.Enumerable;

namespace Eluvion.Pictures.Tests;

/// <summary>The sources of a post liking with an UnknownPost of its own and of another UnknownPost among the comments, each with a doc.</summary>
public sealed class UnknownPostSources() : EnumerableEnvelope<SyntaxTree>(
    new ParsedSources([COMMENTS, LIKING])
)
{
    private const string COMMENTS = """
        namespace Discussion.Comments;
        /// <summary>NoSuchPost, where no post is there to comment on.</summary>
        public sealed class UnknownPost(Guid id) : CraftEnvelope<OneOf<Post, NotFound>, IOptional<OneOf<Comment, NoSuchPost>>>(new ConditionalCraft<OneOf<Post, NotFound>, OneOf<Comment, NoSuchPost>>(new Missing<Post>(), _ => new NoSuchPost()));
        """;

    private const string LIKING = """
        namespace Discussion.Liking;
        /// <summary>NoSuchPost, where no post is there to like.</summary>
        public sealed class UnknownPost(IBranch branch, Guid id) : SeedEnvelope<IOptional<OneOf<Like, NoSuchPost>>>(new ConditionalSeed<OneOf<Like, NoSuchPost>>(() => true, () => new NoSuchPost()));
        public sealed class PostLiking(IBranch branch, Guid id) : UseCaseEnvelope<OneOf<Like, NoSuchPost>>(new UnknownPost(branch, id).Craft(new WishAsLike()));
        """;
}
