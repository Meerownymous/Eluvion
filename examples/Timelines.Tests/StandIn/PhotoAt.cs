using Timelines.UseCases.Photos;

namespace Timelines.Tests.StandIn;

/// <summary>The id the photo at a position of a post is kept under.</summary>
public static class PhotoAt
{
    public static Guid Id(Guid postId, int position) => new PhotoPlaceIdentity().Of(new PhotoPlace(postId, position));
}
