using Eluvion.Craft;
using OneOf;

namespace Eluvion.Tests.Examples;

/// <summary>A craft that hands on half the number it is given, or why it cannot where the number is odd.</summary>
public sealed class Halved() : CraftEnvelope<int, OneOf<int, string>>(number =>
    number % 2 == 0
        ? OneOf<int, string>.FromT0(number / 2)
        : OneOf<int, string>.FromT1("odd")
);
