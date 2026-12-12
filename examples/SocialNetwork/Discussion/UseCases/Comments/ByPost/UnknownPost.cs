using Apia.Memory.Store;
using Apia.Steps;
using Eluvion.Craft;
using OneOf;
using SocialNetwork.Discussion.UseCases.Posts;

namespace SocialNetwork.Discussion.UseCases.Comments.ByPost;

/// <summary>NoSuchPost, where the recall found no post under the id.</summary>
public sealed class UnknownPost(Guid postId)
    : CaseEnvelope<OneOf<Post, NotFound>, OneOf<IReadOnlyList<Comment>, NoSuchPost>>(
        new Missing<Post>(),
        new NoSuchPost(postId)
    );
