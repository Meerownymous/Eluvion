using Apia;
using Apia.Memory.Blobs;
using Eluvion.Effect;
using Apia.Memory.Branch;
using Timelines.UseCases.Photos;
using Timelines.UseCases.Photos.SharedQueries;
using Timelines.UseCases.Tags;
using Timelines.UseCases.Tags.SharedQueries;

namespace Timelines.UseCases.Posts.Deletion;

/// <summary>The post staged as deleted in the branch, with every tag on it and its photos.</summary>
public sealed class PostGone(IBranch branch) : EffectEnvelope<Deleted>(async gone =>
{
    await branch.Delete<Post>(gone.Id);
    await foreach (var tag in
        branch.Aggregate(
            new TagsByPostsQuery([gone.Id])
        )
    )
        await branch.Delete<Tag>(tag.TagId);
    await foreach (var photo in
        branch.Aggregate(
            new PostPhotosByPostsQuery([gone.Id])
        )
    )
    {
        await branch.Delete<PostPhoto>(photo.PhotoId);
        await branch.Delete<AsBlob<Photo>>(photo.PhotoId);
    }
});
