using Apia;
using Apia.Memory.Branch;
using Apia.Memory.Branch.Commit;
using Apia.Steps;
using Eluvion.Craft;
using Eluvion.Refusal;
using OneOf;
using Timelines.UseCases.Posts;
using Tonga;

namespace Timelines.UseCases.Timelines;

/// <summary>NoSuchTimeline if the branch doesn't have the timeline to post to, read by id so that the commit protects it.</summary>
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
