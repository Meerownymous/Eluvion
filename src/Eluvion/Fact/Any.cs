using Replycate;

namespace Eluvion.Fact;

/// <summary>Fact that holds for the case of an outcome that is this refusal.</summary>
public sealed class Any<TRefusal>() : FactEnvelope<Type>(
    outcomeCase => outcomeCase == typeof(TRefusal),
    typeof(TRefusal).Name
) where TRefusal : IRefusal;
