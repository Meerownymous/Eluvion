using System.Security.Cryptography;
using System.Text;
using Apia.Identity;

namespace Timelines.UseCases.Posts.Tagging;

/// <summary>The id of a tag derived from its post and label: the same label on the same post has one id.</summary>
public sealed class WishedTagIdentity() : IdentityEnvelope<PostTagging.Wish>(
    new AsIdentity<PostTagging.Wish>(wish =>
        new Guid(
            MD5.HashData(
                Encoding.UTF8.GetBytes($"{wish.PostId:N}/{wish.Label}")
            )
        )
    )
);
