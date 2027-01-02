using Eluvion.Seed;
using Eluvion.Tests.Examples;
using Eluvion.UseCase;
using Eluvion.Watch;
using OneOf;
using Replycate;
using Xunit;

namespace Eluvion.Tests.UseCase;

public sealed class WishlessUseCaseEnvelopeTests
{
    [Fact]
    public async Task Yield_TakesNoWish() =>
        Assert.Equal(
            "Green tea",
            await new StoredTitle(_ => Task.FromResult("Green tea"))
                .Yield()
        );

    [Fact]
    public async Task Yield_RunsAgainOnARefusal()
    {
        var runs = 0;

        Assert.Equal(
            OneOf<string, Conflict>.FromT0("title 2"),
            await new RepeatedTitle(() => ++runs)
                .Yield()
        );
    }

    [Fact]
    public async Task Yield_FinishesItsSection() =>
        Assert.Equal(
            "no title",
            await new VerifiedTitle().Yield()
        );

    [Fact]
    public Task Yield_CancelsTheSteps() =>
        Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            new StoredTitle(async cancel =>
            {
                await Task.Delay(5_000, cancel);
                return "Green tea";
            }).Yield(new CancellationToken(canceled: true))
        );

    [Fact]
    public async Task Yield_RecordsItsSteps()
    {
        var passages = new List<Passage>();
        await new VerifiedTitle()
            .Extended(new RecordedSteps(new ListRecording(passages)))
            .Yield();

        Assert.NotEmpty(passages);
    }
}
