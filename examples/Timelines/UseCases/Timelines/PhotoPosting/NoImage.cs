using Apia.Memory.Blobs;
using Apia.Memory.Branch.Commit;
using Eluvion.Seed;
using OneOf;
using Timelines.UseCases.Posts;

namespace Timelines.UseCases.Timelines.PhotoPosting;

/// <summary>Unacceptable, where the raw data of a picture is not an image.</summary>
public sealed class NoImage(IReadOnlyList<IBlob<string>> pictures)
    : CaseEnvelope<OneOf<Post, NoSuchTimeline, Unacceptable, Stale>>(
        () => pictures.Any(picture => !picture.Details()
            .StartsWith("image/", StringComparison.Ordinal)
        ),
        new Unacceptable("Every picture of a photo post must be an image.")
    );
