using Apia.Memory.Blobs;
using Timelines.UseCases.Photos;
using Timelines.UseCases.Posts;
using Timelines.UseCases.Tags;
using Timelines.UseCases.Timelines;

namespace Timelines.Tests.StandIn;

/// <summary>The id an entity is kept under, as the Timelines blueprint names it.</summary>
public static class TimelinesIds
{
    public static Guid Of(object entity) =>
        entity switch
        {
            Timeline timeline => new TimelineIdentity()
                .Of(timeline),
            Post post => new PostIdentity()
                .Of(post),
            Tag tag => new TagIdentity()
                .Of(tag),
            AsBlob<Photo> photo => new PhotoIdentity()
                .Of(photo.Details()),
            PostPhoto photo => new PostPhotoIdentity()
                .Of(photo),
            _ => throw new InvalidOperationException($"No identity for {entity.GetType().Name}.")
        };
}
