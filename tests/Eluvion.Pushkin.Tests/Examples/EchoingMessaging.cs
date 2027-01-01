using OneOf;
using Pushkin;

namespace Eluvion.Pushkin.Tests.Examples;

/// <summary>Messaging that answers each push with its installation id.</summary>
public sealed class EchoingMessaging : IMessaging
{
    public Task<OneOf<Accepted, NoSuchPhone, Failed>> Send(AddressedPush push, CancellationToken cancel = default) =>
        Task.FromResult<OneOf<Accepted, NoSuchPhone, Failed>>(new NoSuchPhone(push.InstallationId()));
}
