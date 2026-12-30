using Apia.Identity;

namespace Timelines.UseCases.Tags;

/// <summary>Identity of a tag, which is its own id.</summary>
public sealed class TagIdentity() : IdentityEnvelope<Tag>(entity => entity.TagId);
