using Apia;
using Apia.Memory;
using Apia.Steps;
using Eluvion.Craft;
using OneOf;
using SocialNetwork.Discussion.UseCases.Posts;
using Tonga;

namespace SocialNetwork.Discussion.UseCases.Comments.ByPost;

/// <summary>NoSuchPost, where the recall holds no post under the id wished for.</summary>
public sealed class UnknownPost(IRecall recall)
    : CraftEnvelope<CommentsByPost.Wish, IOptional<OneOf<IReadOnlyList<Comment>, NoSuchPost>>>(
        new ConditionalCraft<CommentsByPost.Wish, OneOf<IReadOnlyList<Comment>, NoSuchPost>>(
            async wish =>
                new Missing<Post>()
                    .Holds(
                        await recall.Entities<Post>()
                            .Entity(wish.PostId)
                    ),
            wish => new NoSuchPost(wish.PostId)
        )
    );
