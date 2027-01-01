using Pushkin;
using Tonga.Scalar;

namespace Eluvion.Pushkin.Tests.Examples;

/// <summary>Push to the phone in the kitchen, which says that the tea is ready.</summary>
public sealed class TeaPush() : ScalarEnvelope<AddressedPush>(() =>
    new AddressedPush(
        "kitchen",
        new Push(Guid.Empty, "Tea", "Ready", new Dictionary<string, string>(), "orders", DateTimeOffset.MaxValue)
    )
);
