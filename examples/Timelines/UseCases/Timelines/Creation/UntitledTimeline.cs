using Apia.Memory.Branch.Commit;
using Eluvion.Seed;
using OneOf;

namespace Timelines.UseCases.Timelines.Creation;

/// <summary>Unacceptable, where the wish names no title.</summary>
public sealed class UntitledTimeline(TimelineCreation.Wish wish)
    : CaseEnvelope<OneOf<Timeline, Unacceptable, Stale>>(
        () => string.IsNullOrWhiteSpace(wish.Title),
        new Unacceptable("A timeline needs a title.")
    );
