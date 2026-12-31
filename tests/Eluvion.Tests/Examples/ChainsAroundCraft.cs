using Eluvion.Craft;
using Eluvion.Effect;
using Eluvion.Flow;
using Eluvion.Reversible;
using Eluvion.Seed;
using Eluvion.Trigger;
using OneOf;
using Tonga;
using Tonga.Optional;
using Xunit;

namespace Eluvion.Tests.Examples;

/// <summary>Chains that each run the given craft once, one for every way to do so, with a name.</summary>
public sealed class ChainsAroundCraft : TheoryData<string, Func<ISeed<int>, ICraft<int, int>, ISeed<int>>>
{
    public ChainsAroundCraft()
    {
        AddSteps();
        AddLinks();
        AddChoices();
        AddFailures();
        AddSections();
        AddFlows();
    }

    private void AddSteps()
    {
        Add("craft", (seed, craft) => seed.Craft(craft));
        Add(
            "effect",
            (seed, craft) =>
                seed.Effect(
                    AsEffect(craft)
                )
        );
        Add(
            "trigger",
            (seed, craft) =>
                seed.Trigger(
                    AsTrigger(craft)
                )
        );
        Add("craft function", (seed, craft) => seed.Craft((value, cancel) => craft.Yield(value, cancel)));
        Add("effect function", (seed, craft) => seed.Effect((value, cancel) => craft.Yield(value, cancel)));
        Add("trigger function", (seed, craft) => seed.Trigger(cancel => craft.Yield(1, cancel)));
        Add(
            "trigger as effect",
            (seed, craft) =>
                seed.Effect(
                    new TriggerAsEffect<int>(
                        AsTrigger(craft)
                    )
                )
        );
    }

    private void AddLinks()
    {
        Add(
            "craft after craft",
            (seed, craft) =>
                seed.Craft(
                    new Doubled()
                        .Craft(craft)
                )
        );
        Add(
            "effect after craft",
            (seed, craft) =>
                seed.Craft(
                    new Doubled()
                        .Effect(
                            AsEffect(craft)
                        )
                )
        );
        Add(
            "trigger after craft",
            (seed, craft) =>
                seed.Craft(
                    new Doubled()
                        .Trigger(
                            AsTrigger(craft)
                        )
                )
        );
        Add(
            "craft after effect",
            (seed, craft) =>
                seed.Craft(
                    new Kept<int>()
                        .Craft(craft)
                )
        );
        Add(
            "effect after effect",
            (seed, craft) =>
                seed.Effect(
                    new Kept<int>()
                        .Effect(
                            AsEffect(craft)
                        )
                )
        );
        Add(
            "trigger after effect",
            (seed, craft) =>
                seed.Effect(
                    new Kept<int>()
                        .Trigger(
                            AsTrigger(craft)
                        )
                )
        );
        Add(
            "craft after trigger",
            (seed, craft) =>
                seed.Craft(
                    new NothingTaken()
                        .Craft(craft)
                )
        );
        Add(
            "effect after trigger",
            (seed, craft) =>
                seed.Effect(
                    new NothingTaken()
                        .Effect(
                            AsEffect(craft)
                        )
                )
        );
        Add(
            "trigger after trigger",
            (seed, craft) =>
                seed.Trigger(
                    new NothingTaken()
                        .Trigger(
                            AsTrigger(craft)
                        )
                )
        );
    }

    private void AddChoices()
    {
        Add(
            "branch of crafts",
            (seed, craft) =>
                seed.Branch(
                    () => true,
                    craft,
                    new Doubled()
                )
        );
        Add(
            "branch of effects",
            (seed, craft) =>
                seed.Branch(
                    () => true,
                    AsEffect(craft),
                    new Kept<int>()
                )
        );
        Add(
            "branch of triggers",
            (seed, craft) =>
                seed.Branch(
                    () => true,
                    AsTrigger(craft),
                    new NothingTaken()
                )
        );
        Add(
            "case of a switch",
            (seed, craft) =>
                seed.Switch(
                    [
                        AsCase(craft)
                    ],
                    new Doubled()
                )
        );
        Add(
            "otherwise of a switch",
            (seed, craft) =>
                seed.Switch(
                    [],
                    craft
                )
        );
        Add(
            "condition of a craft",
            (seed, craft) =>
                seed.Switch(
                    [
                        AsCondition(craft)
                    ],
                    new Doubled()
                )
        );
        Add(
            "case of a union",
            (seed, craft) =>
                seed.Effect(
                    AsCases(craft)
                )
        );
        Add(
            "gate",
            (seed, craft) =>
                seed.Effect(
                    AsGate(craft)
                )
        );
    }

    private void AddFailures()
    {
        Add("retried craft", (seed, craft) => seed.CraftOrRetry(craft, 2));
        Add(
            "retried effect",
            (seed, craft) =>
                seed.EffectOrRetry(
                    AsEffect(craft),
                    2
                )
        );
        Add("craft with a fallback", (seed, craft) => seed.CraftOrFallback(craft, () => 0));
        Add(
            "fallback",
            (seed, craft) =>
                seed.CraftOrFallback(
                    new AfterFailures(1),
                    craft
                )
        );
        Add(
            "failure as a case",
            (seed, craft) =>
                seed.Craft(
                    new FailureAsCase<int, int, SectionBroke, int>(craft, value => value, _ => 0)
                )
        );
    }

    private void AddSections()
    {
        Add(
            "refusal",
            (seed, craft) =>
                seed
                    .VerifiedAgainst(
                        AsCase(craft)
                    ).Settled()
        );
        Add(
            "refusal without the value",
            (seed, craft) =>
                seed
                    .VerifiedAgainst(
                        AsSeedCase(craft)
                    ).Settled()
        );
        Add(
            "craft of a section",
            (seed, craft) =>
                seed
                    .VerifiedAgainst(new NoCase())
                    .Craft(craft)
                    .Settled()
        );
        Add(
            "effect of a reversible section",
            (seed, craft) =>
                seed
                    .Reversible(new Kept<ReversalFailure<int>>())
                    .Effect(
                        AsEffect(craft)
                    ).Settled()
        );
        Add(
            "craft of a reversible section",
            (seed, craft) =>
                seed
                    .Reversible(new Kept<ReversalFailure<int>>())
                    .Craft(craft)
                    .Settled()
        );
    }

    private void AddFlows()
    {
        Add(
            "craft of a flow",
            (seed, craft) =>
                Summed(
                    AsFlow(seed)
                        .Craft(craft)
                )
        );
        Add(
            "effect of a flow",
            (seed, craft) =>
                Summed(
                    AsFlow(seed)
                        .Effect(
                            AsEffect(craft)
                        )
                )
        );
        Add(
            "trigger of a flow",
            (seed, craft) =>
                Summed(
                    AsFlow(seed)
                        .Trigger(
                            AsTrigger(craft)
                        )
                )
        );
        Add(
            "craft of a selected flow",
            (seed, craft) =>
                Summed(
                    AsFlow(seed)
                        .Matching(_ => true)
                        .Craft(craft)
                )
        );
        Add(
            "craft before the last value",
            (seed, craft) =>
                First(
                    AsFlow(seed)
                        .Craft(craft)
                        .LastSpawned()
                )
        );
        Add(
            "craft before the first value",
            (seed, craft) =>
                First(
                    AsFlow(seed)
                        .Craft(craft)
                        .FirstSpawned()
                )
        );
    }

    private static IEffect<int> AsEffect(ICraft<int, int> craft) => new CraftAsEffect<int, int>(craft);

    private static ITrigger AsTrigger(ICraft<int, int> craft) => new AsTrigger(cancel => craft.Yield(1, cancel));

    private static ICraft<int, IOptional<int>> AsCase(ICraft<int, int> craft) =>
        new ConditionalCraft<int, int>((_, _) => Task.FromResult(true), craft);

    private static ICraft<int, IOptional<int>> AsCondition(ICraft<int, int> craft) =>
        new ConditionalCraft<int, int>(async (value, cancel) => await craft.Yield(value, cancel) > 0, value => value);

    private static ISeed<IOptional<int>> AsSeedCase(ICraft<int, int> craft) =>
        new ConditionalSeed<int>(async cancel => await craft.Yield(1, cancel) > 0, 1);

    private static IEffect<int> AsCases(ICraft<int, int> craft) =>
        new AsEffect<int>((value, cancel) =>
            new Cases<int, string>(_ => AsEffect(craft), _ => new Kept<string>())
                .Act(value, cancel)
        );

    private static IEffect<int> AsGate(ICraft<int, int> craft) =>
        new AsEffect<int>((value, cancel) =>
            new AtLeast<int>(
                1,
                new AsEffect<IEnumerable<int>>((_, given) => craft.Yield(value, given)),
                new Kept<IEnumerable<int>>()
            ).Act([value], cancel)
        );

    private static IFlow<int> AsFlow(ISeed<int> seed) =>
        seed
            .Craft<int, IEnumerable<int>>(value => new[] { value })
            .Spread();

    private static ISeed<int> Summed(IFlow<int> flow) =>
        flow
            .Drained()
            .Craft(values => values.Sum());

    private static ISeed<int> First(ISeed<IOptional<int>> spawned) => spawned.Craft(value => value.Value());

    private sealed class NoCase() : CraftEnvelope<int, IOptional<int>>(_ => new OptEmpty<int>());
}
