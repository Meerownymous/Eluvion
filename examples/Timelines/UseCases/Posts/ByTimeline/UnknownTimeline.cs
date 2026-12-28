using Apia;
using Apia.Memory;
using Apia.Steps;
using Eluvion.Craft;
using OneOf;
using Timelines.UseCases.Posts.SharedQueries;
using Timelines.UseCases.Timelines;
using Tonga;

namespace Timelines.UseCases.Posts.ByTimeline;

/// <summary>NoSuchTimeline, where the recall holds no timeline under the id wished for.</summary>
public sealed class UnknownTimeline(IRecall recall)
    : CraftEnvelope<PostsByTimeline.Wish, IOptional<OneOf<IReadOnlyList<PostAndLabels>, NoSuchTimeline>>>(
        new ConditionalCraft<PostsByTimeline.Wish, OneOf<IReadOnlyList<PostAndLabels>, NoSuchTimeline>>(
            async wish =>
                new Missing<Timeline>()
                    .Holds(
                        await recall.Entities<Timeline>()
                            .Entity(wish.TimelineId)
                    ),
            wish => new NoSuchTimeline(wish.TimelineId)
        )
    );
