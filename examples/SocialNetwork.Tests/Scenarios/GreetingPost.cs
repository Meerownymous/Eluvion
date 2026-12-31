using Apia.StandIn.Planting;
using SocialNetwork.Discussion.UseCases.Posts;

namespace SocialNetwork.Tests.Scenarios;

/// <summary>Post with this id that says hello.</summary>
public sealed class GreetingPost(Guid postId, params IBelonging<Post>[] belongings)
    : PlantableEnvelope(() =>
        new PlantableEntity<Post>(
            new Post(postId, Guid.NewGuid(), "Hello", new DateTime(2026, 1, 1, 12, 0, 0, DateTimeKind.Utc)),
            belongings
        )
    );
