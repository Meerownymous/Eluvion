using Apia.Memory.Blobs;
using Apia.Memory.Branch.Commit;
using Eluvion.Seed;
using OneOf;
using Timelines.UseCases.Posts;

namespace Timelines.UseCases.Timelines.PhotoPosting;

/// <summary>Unacceptable, where no picture is handed in.</summary>
public sealed class NoPicture(IReadOnlyList<IBlob<string>> pictures)
    : CaseEnvelope<OneOf<Post, NoSuchTimeline, Unacceptable, Stale>>(
        () => pictures.Count == 0,
        new Unacceptable("A photo post needs a picture.")
    );
