using OneOf;
using Pushkin;
using Xunit;

namespace Eluvion.Pushkin.Tests.Examples;

/// <summary>Each answer of a messaging, made of an installation id.</summary>
public sealed class EveryAnswer : TheoryData<Func<string, OneOf<Accepted, NoSuchPhone, Failed>>>
{
    public EveryAnswer()
    {
        Add(installationId => new Accepted(installationId));
        Add(installationId => new NoSuchPhone(installationId));
        Add(installationId => new Failed(installationId, TimeSpan.Zero));
    }
}
