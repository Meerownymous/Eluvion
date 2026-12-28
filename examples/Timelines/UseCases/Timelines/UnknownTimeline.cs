using Apia;
using Apia.Memory.Branch;
using Apia.Memory.Branch.Commit;
using Apia.Steps;
using Eluvion.Craft;
using OneOf;
using Timelines.UseCases.Posts;
using Tonga;

namespace Timelines.UseCases.Timelines;

/// <summary>NoSuchTimeline, where the branch holds no timeline the post goes into, read by id for the commit to protect it.</summary>
public sealed class UnknownTimeline(IBranch branch)
    : CraftEnvelope<Post, IOptional<OneOf<Post, NoSuchTimeline, Unacceptable, Stale>>>(
        new ConditionalCraft<Post, OneOf<Post, NoSuchTimeline, Unacceptable, Stale>>(
            async post =>
                new Missing<Timeline>()
                    .Holds(
                        await branch.Entities<Timeline>()
                            .Entity(post.TimelineId)
                    ),
            post => new NoSuchTimeline(post.TimelineId)
        )
    );
