using Eluvion.Effect;
using Eluvion.Flow;
using Eluvion.Seed;
using Eluvion.Tests.Examples;
using Eluvion.Watch;
using Xunit;

namespace Eluvion.Tests.Watch;

public sealed class WatchedTests
{
    [Fact]
    public async Task YieldsWhatTheSeedYields() =>
        Assert.Equal(
            42,
            await new Watched<int>(
                21.AsSeed().Craft(new Doubled()),
                new AsEffect<Passage>(_ => { })
            )
                .Yield()
        );

    [Fact]
    public async Task NotesWhatACraftTookAndYielded()
    {
        var passages = new List<Passage>();
        await new Watched<int>(
            21.AsSeed().Craft(new Doubled()),
            new InList<Passage>(passages)
        )
            .Yield();
        Assert.Equal(
            ["Took 21", "Yielded 42"],
            passages.Select(passage => $"{passage.Deed} {passage.Value}")
        );
    }

    [Fact]
    public async Task WatchesARunOverAStretchOfCode()
    {
        var passages = new List<Passage>();
        using (Watching.Over(
            new InList<Passage>(passages)
        ))
            await 21.AsSeed().Craft(new Doubled()).Yield();
        Assert.Equal(
            ["Took 21", "Yielded 42"],
            passages.Select(passage => $"{passage.Deed} {passage.Value}")
        );
    }

    [Fact]
    public async Task WatchesNothingAfterTheStretch()
    {
        var passages = new List<Passage>();
        using (Watching.Over(
            new InList<Passage>(passages)
        ))
        { }
        await 21.AsSeed().Craft(new Doubled()).Yield();
        Assert.Empty(passages);
    }

    [Fact]
    public async Task NotesTheStepItself()
    {
        var passages = new List<Passage>();
        var doubled = new Doubled();
        await new Watched<int>(
            21.AsSeed().Craft(doubled),
            new InList<Passage>(passages)
        )
            .Yield();
        Assert.All(passages, passage => Assert.Same(doubled, passage.Step));
    }

    [Fact]
    public async Task NotesWhatAnEffectActedOn()
    {
        var passages = new List<Passage>();
        await new Watched<int>(
            7.AsSeed().Effect(
                new InList<int>(new List<int>())
            ),
            new InList<Passage>(passages)
        )
            .Yield();
        Assert.Equal(
            ["Acted 7"],
            passages.Select(passage => $"{passage.Deed} {passage.Value}")
        );
    }

    [Fact]
    public async Task NotesThatATriggerFired()
    {
        var passages = new List<Passage>();
        await new Watched<int>(
            7.AsSeed().Trigger(
                new Rung(new List<string>(), "rung")
            ),
            new InList<Passage>(passages)
        )
            .Yield();
        Assert.Equal(
            [Deed.Fired],
            passages.Select(passage => passage.Deed)
        );
    }

    [Fact]
    public async Task NotesEveryValueAFlowLetThrough()
    {
        var passages = new List<Passage>();
        await new Watched<IEnumerable<int>>(
            new AsSeed<IEnumerable<int>>(new List<int> { 1, 2, 3, 4 })
                .Spread()
                .Matching(new Positive())
                .Drained(),
            new InList<Passage>(passages)
        )
            .Yield();
        Assert.Equal(
            ["1", "1", "2", "2", "3", "3", "4", "4"],
            passages.Where(passage => passage.Deed == Deed.Spawned)
                .Select(passage => $"{passage.Value}")
        );
    }

    [Fact]
    public async Task NotesWhatAStepThrew()
    {
        var passages = new List<Passage>();
        var cause = new InvalidOperationException("broken");
        await Record.ExceptionAsync(
            () =>
                new Watched<int>(
                    7.AsSeed().Effect(
                        new Broken<int>(cause)
                    ),
                    new InList<Passage>(passages)
                )
                    .Yield()
        );
        Assert.Same(
            cause,
            passages.Single(passage => passage.Deed == Deed.Threw).Value
        );
    }

    [Fact]
    public async Task LetsWhatAStepThrewCarryOnOutwards() =>
        Assert.IsType<InvalidOperationException>(
            await Record.ExceptionAsync(
                () =>
                    new Watched<int>(
                        7.AsSeed().Effect(
                            new Broken<int>(
                                new InvalidOperationException("broken")
                            )
                        ),
                        new AsEffect<Passage>(_ => { })
                    )
                        .Yield()
            )
        );

    [Fact]
    public async Task NotesNothingOnceTheRunIsOver()
    {
        var passages = new List<Passage>();
        var chain = 21.AsSeed().Craft(new Doubled());
        await new Watched<int>(
            chain,
            new InList<Passage>(passages)
        )
            .Yield();
        await chain.Yield();
        Assert.Equal(2, passages.Count);
    }

    [Fact]
    public async Task WatchesARunHandedOverAsAFunction()
    {
        var passages = new List<Passage>();
        await new Watched<int>(
            () =>
                21.AsSeed().Craft(new Doubled()).Yield(),
            new InList<Passage>(passages)
        )
            .Yield();
        Assert.Equal(2, passages.Count);
    }
}
