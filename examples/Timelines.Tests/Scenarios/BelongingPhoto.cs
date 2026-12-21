using Apia.Memory.Blobs;
using Apia.Test.Shared.Seeding;
using Timelines.Tests.StandIn;
using Timelines.UseCases.Photos;
using Timelines.UseCases.Posts;

namespace Timelines.Tests.Scenarios;

/// <summary>A JPEG photo under the given id, at a position of the post it belongs to, whose raw data is the text.</summary>
public sealed class BelongingPhoto(Guid photoId, int position, string raw)
    : BelongingEnvelope<Post>(post =>
        new Scenario(
            new Seed<PostPhoto>(
                new PostPhoto(photoId, post.PostId, position)
            ),
            new Seed<IBlob<Photo>>(
                new AsBlob<Photo>(
                    new Photo(photoId, "image/jpeg"),
                    new TextContent(raw)
                )
            )
        )
    );
