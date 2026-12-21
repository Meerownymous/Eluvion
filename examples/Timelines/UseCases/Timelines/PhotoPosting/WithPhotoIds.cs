using Apia.Memory.Blobs;
using Eluvion.Craft;
using Timelines.UseCases.Posts;

namespace Timelines.UseCases.Timelines.PhotoPosting;

/// <summary>The post with a new photo id for each picture, at every yield.</summary>
public sealed class WithPhotoIds(IReadOnlyList<IBlob<string>> pictures) : CraftEnvelope<Post, PicturedPost>(post =>
    new PicturedPost(
        post,
        pictures.Select(_ => Guid.NewGuid())
            .ToList()
    )
);
