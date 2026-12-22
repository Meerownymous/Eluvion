using System.Text;
using Apia.Identity;

namespace Timelines.UseCases.Timelines.Posting;

/// <summary>The identity of an attachment by its position, one for each post and position.</summary>
public sealed class AttachmentPositionIdentity() : IdentityEnvelope<(Guid PostId, int Position)>(
    new AsIdentity<(Guid PostId, int Position)>(place =>
        new BytesIdentity()
            .Of(
                Encoding.UTF8.GetBytes($"{place.PostId:N}/{place.Position}")
            )
    )
);
