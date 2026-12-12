using Apia.Memory.Branch.Commit;
using Eluvion.Seed;
using OneOf;
using Timelines.UseCases.Posts;

namespace Timelines.UseCases.Timelines.PhotoPosting;

/// <summary>Unacceptable, where the raw data of the wish is not an image.</summary>
public sealed class NoImage(TimelinePhotoPosting.Wish wish)
    : CaseEnvelope<OneOf<Post, NoSuchTimeline, Unacceptable, Stale>>(
        () => !wish.MediaType.StartsWith("image/", StringComparison.Ordinal),
        new Unacceptable($"A photo cannot be remembered from raw data in {wish.MediaType}.")
    );
