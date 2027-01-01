using OneOf;
using Pushkin;

namespace Eluvion.Pushkin.Tests.Examples;

/// <summary>Messaging that makes each answer of the installation id.</summary>
public sealed class EchoingMessaging(
    Func<string, OneOf<Accepted, NoSuchPhone, Failed>> installationIdAsAnswer
) : IMessaging
{
    public Task<OneOf<Accepted, NoSuchPhone, Failed>> Send(AddressedPush push, CancellationToken cancel = default) =>
        Task.FromResult(installationIdAsAnswer(push.InstallationId()));
}
