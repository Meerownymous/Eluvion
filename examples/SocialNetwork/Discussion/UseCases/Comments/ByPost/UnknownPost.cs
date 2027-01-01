using Apia;
using Apia.Memory;
using Apia.Steps;
using Eluvion.Craft;
using Eluvion.Refusal;
using OneOf;
using SocialNetwork.Discussion.UseCases.Posts;
using Tonga;

namespace SocialNetwork.Discussion.UseCases.Comments.ByPost;

/// <summary>NoSuch if the recall has no post with the id in the wish.</summary>
public sealed class UnknownPost(IRecall recall)
    : CraftEnvelope<CommentsByPost.Wish, IOptional<OneOf<IReadOnlyList<Comment>, NoSuch<Guid>>>>(
        new ConditionalCraft<CommentsByPost.Wish, OneOf<IReadOnlyList<Comment>, NoSuch<Guid>>>(
            async wish =>
                new Missing<Post>()
                    .Holds(
                        await recall.Entities<Post>()
                            .Entity(wish.PostId)
                    ),
            wish => new NoSuch<Guid>(wish.PostId)
        )
    );
