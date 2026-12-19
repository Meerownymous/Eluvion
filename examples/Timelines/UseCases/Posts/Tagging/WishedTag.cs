using Eluvion.Seed;
using Timelines.UseCases.Tags;

namespace Timelines.UseCases.Posts.Tagging;

/// <summary>The tag the wish asks for, under the id its post and label give it.</summary>
public sealed class WishedTag(PostTagging.Wish wish) : SeedEnvelope<Tag>(() =>
    Task.FromResult(
        new Tag(
            new TagIdFromPostAndLabel()
                .Of(wish),
            wish.PostId,
            wish.OwnerId,
            wish.Label
        )
    )
);
