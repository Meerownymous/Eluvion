using Apia.StandIn.Seeding;
using Timelines.UseCases.Posts;
using Timelines.UseCases.Tags;

namespace Timelines.Tests.Scenarios;

/// <summary>Tags of a post, one for each label.</summary>
public sealed class BelongingTags(params string[] labels)
    : BelongingEnvelope<Post>(post =>
        new Scenario(
            labels
                .Select(label =>
                    new Seed<Tag>(new Tag(Guid.NewGuid(), post.PostId, post.OwnerId, label))
                ).ToArray<IPlantable>()
        )
    );
