using OneOf;
using Pushkin;

namespace Eluvion.Pushkin;

/// <summary>Push that was sent, with the answer to it.</summary>
public sealed record AnsweredPush(AddressedPush Push, OneOf<Accepted, NoSuchPhone, Failed> Answer);
