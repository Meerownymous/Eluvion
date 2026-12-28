using Eluvion.Craft;
using Tonga;

namespace Eluvion.Tests.Examples;

/// <summary>A case that answers "negative" for a number below zero.</summary>
public sealed class Negative()
    : CraftEnvelope<int, IOptional<string>>(
        new GivenCase<int, string>(
            number => number < 0,
            _ => "negative"
        )
    );
