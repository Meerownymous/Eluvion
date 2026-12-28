using Apia;
using Apia.Memory.Branch;
using Apia.Memory.Branch.Commit;
using Apia.Steps;
using Eluvion.Craft;
using OneOf;
using Timelines.UseCases.Tags;
using Tonga;

namespace Timelines.UseCases.Posts.Tagging;

/// <summary>NoSuchPost, where the branch holds no post the tag is on, read by id for the commit to protect it.</summary>
public sealed class UnknownPost(IBranch branch)
    : CraftEnvelope<Tag, IOptional<OneOf<Tag, NoSuchPost, Unacceptable, Stale>>>(
        new ConditionalCraft<Tag, OneOf<Tag, NoSuchPost, Unacceptable, Stale>>(
            async tag =>
                new Missing<Post>()
                    .Holds(
                        await branch.Entities<Post>()
                            .Entity(tag.PostId)
                    ),
            tag => new NoSuchPost(tag.PostId)
        )
    );
