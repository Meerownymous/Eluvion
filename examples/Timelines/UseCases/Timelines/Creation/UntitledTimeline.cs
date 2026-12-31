using Apia.Memory.Branch.Commit;
using Eluvion.Craft;
using Eluvion.Refusal;
using OneOf;
using Tonga;

namespace Timelines.UseCases.Timelines.Creation;

/// <summary>Unacceptable if the timeline has no title.</summary>
public sealed class UntitledTimeline()
    : CraftEnvelope<Timeline, IOptional<OneOf<Timeline, Unacceptable, Stale>>>(
        new ConditionalCraft<Timeline, OneOf<Timeline, Unacceptable, Stale>>(
            timeline => string.IsNullOrWhiteSpace(timeline.Title),
            _ => new Unacceptable("A timeline needs a title.")
        )
    );
