using Apia.Memory.Blobs;
using Eluvion.Craft;
using Timelines.UseCases.Posts;

namespace Timelines.UseCases.Timelines.PhotoPosting;

/// <summary>The post as a pictured post, with a new photo id for each picture at every yield.</summary>
public sealed class PostAsPicturedPost(IReadOnlyList<IBlob<string>> pictures) : CraftEnvelope<Post, PicturedPost>(post =>
    new PicturedPost(
        post,
        pictures.Select(_ => Guid.NewGuid())
            .ToList()
    )
);
