using Apia.Memory.Branch.Commit;
using Eluvion.Craft;
using OneOf;

namespace Timelines.UseCases.Timelines.Creation;

/// <summary>Unacceptable, where the timeline has no title.</summary>
public sealed class UntitledTimeline()
    : CaseEnvelope<Timeline, OneOf<Timeline, Unacceptable, Stale>>(
        timeline => string.IsNullOrWhiteSpace(timeline.Title),
        _ => new Unacceptable("A timeline needs a title.")
    );
