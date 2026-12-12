using Eluvion.Seed;

namespace SocialNetwork.Discussion.UseCases.Posts.Creation;

/// <summary>The post the wish asks for, under an id of its own and posted at the moment of every yield.</summary>
public sealed class WishedPost(PostCreation.Wish wish, Func<DateTime> now) : SeedEnvelope<Post>(() =>
    Task.FromResult(
        new Post(Guid.NewGuid(), wish.AuthorId, wish.Text, now())
    )
);
