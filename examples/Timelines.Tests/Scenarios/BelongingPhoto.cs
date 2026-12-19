using Apia.Memory.Blobs;
using Apia.Test.Shared.Seeding;
using Timelines.Tests.StandIn;
using Timelines.UseCases.Photos;
using Timelines.UseCases.Posts;

namespace Timelines.Tests.Scenarios;

/// <summary>A JPEG photo under the given id at a position of the post it belongs to, its raw data the given text.</summary>
public sealed class BelongingPhoto(Guid photoId, int position, string raw)
    : BelongingEnvelope<Post>(post =>
        new Scenario(
            new Seed<PostPhoto>(
                new PostPhoto(photoId, post.PostId, position)
            ),
            new Seed<AsBlob<Photo>>(
                new AsBlob<Photo>(
                    new Photo(photoId, "image/jpeg"),
                    new PictureOf(raw)
                )
            )
        )
    );
