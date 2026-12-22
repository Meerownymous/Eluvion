using Apia;
using Apia.Memory;
using Apia.Memory.Blobs;
using Apia.Steps;
using Eluvion.Craft;
using OneOf;
using Timelines.UseCases.Posts;

namespace Timelines.UseCases.Photos.ByPost;

/// <summary>NoSuchPhoto, where the recall holds no post under the id wished for.</summary>
public sealed class UnknownPost(IRecall recall)
    : CaseEnvelope<PhotoByPost.Wish, OneOf<IBlob<Photo>, NoSuchPhoto>>(
        async wish =>
            new Missing<Post>()
                .Holds(
                    await recall.Entities<Post>()
                        .Entity(wish.PostId)
                ),
        wish => new NoSuchPhoto(wish.PostId, wish.Position)
    );
