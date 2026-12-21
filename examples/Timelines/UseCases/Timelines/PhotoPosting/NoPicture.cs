using Apia.Memory.Blobs;
using Apia.Memory.Branch.Commit;
using Eluvion.Craft;
using OneOf;
using Timelines.UseCases.Posts;

namespace Timelines.UseCases.Timelines.PhotoPosting;

/// <summary>Unacceptable, where no picture is handed in.</summary>
public sealed class NoPicture(IReadOnlyList<IBlob<string>> pictures)
    : CaseEnvelope<Post, OneOf<Post, NoSuchTimeline, Unacceptable, Stale>>(
        _ => pictures.Count == 0,
        _ => new Unacceptable("A photo post needs a picture.")
    );
