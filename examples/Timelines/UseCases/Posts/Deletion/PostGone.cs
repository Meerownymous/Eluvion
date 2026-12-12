using Apia;
using Apia.Memory.Blobs;
using Eluvion.Effect;
using Apia.Memory.Branch;
using Timelines.UseCases.Photos;
using Timelines.UseCases.Tags;
using Timelines.UseCases.Tags.SharedQueries;

namespace Timelines.UseCases.Posts.Deletion;

/// <summary>The post staged as deleted in the branch, with every tag on it and its photos.</summary>
public sealed class PostGone(IBranch branch) : EffectEnvelope<Deleted>(async gone =>
{
    var photos = (await branch.Entity<Post>(gone.Id)).Match(post => post.Photos, _ => 0);
    await branch.Delete<Post>(gone.Id);
    await foreach (var tag in branch.Aggregate(new TagsByPostsQuery([gone.Id])))
        await branch.Delete<Tag>(tag.TagId);
    foreach (var position in Enumerable.Range(0, photos))
        await branch.Delete<AsBlob<Photo>>(new PhotoPlaceIdentity().Of(new PhotoPlace(gone.Id, position)));
});
