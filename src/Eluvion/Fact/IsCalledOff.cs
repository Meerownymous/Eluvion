namespace Eluvion.Fact;

/// <summary>The fact that a cancellation was asked for, which does not hold for a timeout.</summary>
public sealed class IsCalledOff() : FactEnvelope<OperationCanceledException>(
    // HttpClient throws its timeout as a cancellation and tells it by the TimeoutException inside alone.
#pragma warning disable STRICT1022
    cancellation => cancellation.InnerException is not TimeoutException,
#pragma warning restore STRICT1022
    nameof(IsCalledOff)
);
