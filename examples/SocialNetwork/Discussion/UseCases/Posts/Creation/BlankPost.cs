using Apia.Memory.Branch.Commit;
using Eluvion.Seed;
using OneOf;
using SocialNetwork.UseCases;

namespace SocialNetwork.Discussion.UseCases.Posts.Creation;

/// <summary>Unacceptable, where the wish has no text to post.</summary>
public sealed class BlankPost(PostCreation.Wish wish)
    : CaseEnvelope<OneOf<Post, Unacceptable, Stale>>(
        () => string.IsNullOrWhiteSpace(wish.Text),
        new Unacceptable("A post needs a text.")
    );
