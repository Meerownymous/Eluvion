using Eluvion.Craft;

namespace SocialNetwork.Discussion.UseCases.Posts.Creation;

/// <summary>The post the wish asks for, under an id of its own and posted at the moment of every yield.</summary>
public sealed class WishAsPost(Func<DateTime> now) : CraftEnvelope<PostCreation.Wish, Post>(wish =>
    new Post(Guid.NewGuid(), wish.AuthorId, wish.Text, now())
);
