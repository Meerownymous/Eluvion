using Tonga.Enumerable;

namespace Eluvion.Seed;

/// <summary>Seed with the value of the first case whose condition holds.</summary>
public sealed class SeedSwitch<TSeed>(IEnumerable<(Func<bool> holds, ISeed<TSeed> seed)> cases) : SeedEnvelope<TSeed>(() =>
    cases.FirstOne(cse => cse.holds(), new InvalidOperationException("No matching case found"))
        .Value().seed
)
{
    /// <summary>Seed that picks the first of the given seeds whose condition holds.</summary>
    public SeedSwitch(params (Func<bool> holds, ISeed<TSeed> seed)[] cases) : this(
        cases.AsMapped(c => (c.holds, c.seed))
    )
    { }

    /// <summary>Seed that picks the first of the given functions whose condition holds.</summary>
    public SeedSwitch(params (Func<bool> holds, Func<TSeed> value)[] cases) : this(
        cases.AsMapped(c => (c.holds, new AsSeed<TSeed>(c.value)))
    )
    { }

    /// <summary>Seed that picks the first of the given AsSeed instances whose condition holds.</summary>
    public SeedSwitch(IEnumerable<(Func<bool> holds, AsSeed<TSeed> seed)> cases) : this(
        cases.AsMapped<(Func<bool> holds, AsSeed<TSeed> seed), (Func<bool> holds, ISeed<TSeed> seed)>(c => (c.holds, c.seed))
    )
    { }

    /// <summary>Seed that picks the first of the given values whose condition holds.</summary>
    public SeedSwitch(params (Func<bool> holds, TSeed value)[] cases) : this(
        cases.AsMapped(c => (c.holds, new AsSeed<TSeed>(c.value)))
    )
    { }
}
