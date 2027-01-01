using Eluvion.Craft;
using OneOf;
using Pushkin;

namespace Eluvion.Pushkin;

/// <summary>Answer of the messaging to the push it sends.</summary>
public sealed class SentPush(IMessaging messaging)
    : CraftEnvelope<AddressedPush, OneOf<Accepted, NoSuchPhone, Failed>>(messaging.Send);
