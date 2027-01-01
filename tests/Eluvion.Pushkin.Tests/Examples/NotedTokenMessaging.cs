using OneOf;
using Pushkin;

namespace Eluvion.Pushkin.Tests.Examples;

/// <summary>Messaging that notes the token of each push.</summary>
public sealed class NotedTokenMessaging(ICollection<CancellationToken> tokens) : IMessaging
{
    public Task<OneOf<Accepted, NoSuchPhone, Failed>> Send(AddressedPush push, CancellationToken cancel = default)
    {
        tokens.Add(cancel);
        return Task.FromResult<OneOf<Accepted, NoSuchPhone, Failed>>(new Accepted("noted"));
    }
}
