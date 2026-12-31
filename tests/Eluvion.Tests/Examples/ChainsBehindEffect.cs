using Eluvion.Craft;
using Eluvion.Effect;
using Eluvion.Flow;
using Eluvion.Seed;
using Eluvion.Tests.Flow;
using Eluvion.Trigger;
using Tonga;
using Tonga.Optional;
using Xunit;

namespace Eluvion.Tests.Examples;

/// <summary>Chains that run the given effect and then a step that ignores the token and notes that it ran, with names.</summary>
public sealed class ChainsBehindEffect : TheoryData<string, Func<IEffect<int>, IList<int>, ISeed<int>>>
{
    public ChainsBehindEffect()
    {
        AddSteps();
        AddChoices();
        AddFlows();
    }

    private void AddSteps()
    {
        Add(
            "craft of a seed",
            (effect, ran) =>
                new CraftedSeed<int, int>(
                    Seeded(effect),
                    Craft(ran)
                )
        );
        Add(
            "effect of a seed",
            (effect, ran) =>
                new SeedLink<int>(
                    Seeded(effect),
                    Effect(ran)
                )
        );
        Add(
            "craft after craft",
            (effect, ran) =>
                Crafted(
                    new CraftLink<int, int, int>(
                        Before(effect),
                        Craft(ran)
                    )
                )
        );
        Add(
            "craft after effect",
            (effect, ran) =>
                Crafted(
                    new Effected<int, int>(
                        effect,
                        Craft(ran)
                    )
                )
        );
        Add(
            "craft after trigger",
            (effect, ran) =>
                Crafted(
                    new Triggered<int, int>(
                        Fired(effect),
                        Craft(ran)
                    )
                )
        );
        Add(
            "effect after effect",
            (effect, ran) =>
                new SeedLink<int>(
                    One(),
                    new EffectLink<int>(
                        effect,
                        Effect(ran)
                    )
                )
        );
        Add(
            "trigger after trigger",
            (effect, ran) =>
                new SeedLink<int>(
                    One(),
                    new TriggerLink(
                        Fired(effect),
                        Trigger(ran)
                    )
                )
        );
    }

    private void AddChoices()
    {
        Add(
            "second case",
            (effect, ran) =>
                Crafted(
                    new CraftSwitch<int, int>(
                        [
                            NoCase(effect),
                            Case(ran)
                        ],
                        new Doubled()
                    )
                )
        );
        Add(
            "otherwise",
            (effect, ran) =>
                Crafted(
                    new CraftSwitch<int, int>(
                        [
                            NoCase(effect)
                        ],
                        Craft(ran)
                    )
                )
        );
        Add(
            "outcome of a craft",
            (effect, ran) =>
                Full(
                    One()
                        .Craft(
                            new ConditionalCraft<int, int>(
                                Holding(effect),
                                Craft(ran)
                            )
                        )
                )
        );
        Add(
            "outcome of a seed",
            (effect, ran) =>
                Full(
                    new ConditionalSeed<int>(
                        Asked(effect),
                        new TokenIgnoringSeed<int>(ran, 1)
                    )
                )
        );
        Add(
            "fallback",
            (effect, ran) =>
                Crafted(
                    new BackFalling<int, int>(
                        Failing(effect),
                        Craft(ran)
                    )
                )
        );
    }

    private void AddFlows()
    {
        Add(
            "craft of a flow",
            (effect, ran) =>
                Summed(
                    new CraftedFlow<int, int>(
                        Flow(effect),
                        Craft(ran)
                    )
                )
        );
        Add(
            "effect of a flow",
            (effect, ran) =>
                Summed(
                    new FlowLink<int>(
                        Flow(effect),
                        Effect(ran)
                    )
                )
        );
    }

    private static ICraft<int, int> Craft(IList<int> ran) => new TokenIgnoringCraft<int, int>(ran, value => value);

    private static IEffect<int> Effect(IList<int> ran) => new TokenIgnoringEffect<int>(ran);

    private static ITrigger Trigger(IList<int> ran) => new TokenIgnoringTrigger(ran);

    private static ISeed<int> One() => new AsSeed<int>(1);

    private static ISeed<int> Seeded(IEffect<int> effect) =>
        One()
            .Effect(effect);

    private static ISeed<int> Crafted(ICraft<int, int> craft) =>
        One()
            .Craft(craft);

    private static ICraft<int, int> Before(IEffect<int> effect) => new Unchanged<int>(effect);

    private static ITrigger Fired(IEffect<int> effect) => new AsTrigger(cancel => effect.Act(1, cancel));

    private static ICraft<int, IOptional<int>> NoCase(IEffect<int> effect) =>
        new AsCraft<int, IOptional<int>>(async (value, cancel) =>
        {
            await effect.Act(value, cancel);
            return new OptEmpty<int>();
        });

    private static ICraft<int, IOptional<int>> Case(IList<int> ran) =>
        new TokenIgnoringCraft<int, IOptional<int>>(ran, value => new OptFull<int>(value));

    private static ICraft<int, int> Failing(IEffect<int> effect) =>
        new Unchanged<int>(
            new BrokenAfter<int>(effect)
        );

    private static Func<int, CancellationToken, Task<bool>> Holding(IEffect<int> effect) =>
        async (value, cancel) =>
        {
            await effect.Act(value, cancel);
            return true;
        };

    private static Func<CancellationToken, Task<bool>> Asked(IEffect<int> effect) => cancel => Holding(effect)(1, cancel);

    private static ISeed<int> Full(ISeed<IOptional<int>> seed) => seed.Craft(value => value.Value());

    private static IFlow<int> Flow(IEffect<int> effect) =>
        new AsFlow<int>(
            new AsAsyncEnumerable<int>([1])
        ).Effect(effect);

    private static ISeed<int> Summed(IFlow<int> flow) =>
        flow
            .Drained()
            .Craft(values => values.Sum());
}
