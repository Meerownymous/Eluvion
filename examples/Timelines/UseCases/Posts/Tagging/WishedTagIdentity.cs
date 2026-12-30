using System.Security.Cryptography;
using System.Text;
using Apia.Identity;

namespace Timelines.UseCases.Posts.Tagging;

/// <summary>Identity of a tag, unique for each post and label.</summary>
public sealed class WishedTagIdentity() : IdentityEnvelope<PostTagging.Wish>(
    new AsIdentity<PostTagging.Wish>(wish =>
        new Guid(
            MD5.HashData(
                Encoding.UTF8.GetBytes($"{wish.PostId:N}/{wish.Label}")
            )
        )
    )
);
