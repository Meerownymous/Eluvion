using Apia.Memory.Blobs;
using Apia.StandIn;
using Timelines.UseCases.Photos;
using Timelines.UseCases.Posts;
using Timelines.UseCases.Tags;
using Timelines.UseCases.Timelines;

namespace Timelines.Tests.StandIn;

/// <summary>The id an entity is kept under, as the Timelines blueprint names it.</summary>
public static class TimelinesIds
{
    public static Guid Of(object entity) =>
        new StandInIds()
            .With<Timeline>(new TimelineIdentity().Of)
            .With<Post>(new PostIdentity().Of)
            .With<Tag>(new TagIdentity().Of)
            .With<AsBlob<Photo>>(photo =>
                new PhotoIdentity()
                    .Of(photo.Details())
            )
            .With<PostPhoto>(new PostPhotoIdentity().Of)
            .Of(entity);
}
