namespace Eluvion.Flow;

/// <summary>A flow spawning every value a seed yields, one after another.</summary>
public sealed class SpreadFlow<T> : FlowEnvelope<T>
{
    /// <summary>A flow spawning every item of the collection a seed yields.</summary>
    public SpreadFlow(ISeed<IEnumerable<T>> origin) : base(
        origin.Opened(
            new SpreadOpening<T>()
        )
    )
    { }

    /// <summary>A flow spawning every value of the async sequence a seed yields.</summary>
    public SpreadFlow(ISeed<IAsyncEnumerable<T>> origin) : base(
        origin.Opened(
            new AsyncSpreadOpening<T>()
        )
    )
    { }
}
