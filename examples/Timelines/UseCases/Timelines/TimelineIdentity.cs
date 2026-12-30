using Apia.Identity;

namespace Timelines.UseCases.Timelines;

/// <summary>Identity of a timeline, which is its own id.</summary>
public sealed class TimelineIdentity() : IdentityEnvelope<Timeline>(entity => entity.TimelineId);
