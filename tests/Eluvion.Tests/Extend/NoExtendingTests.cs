using Eluvion.Extend;
using Eluvion.Tests.Examples;
using Xunit;

namespace Eluvion.Tests.Extend;

public sealed class NoExtendingTests
{
    [Fact]
    public void Extended_AnswersTheCraftItself()
    {
        var craft = new Doubled();
        Assert.Same(
            craft,
            new NoExtending()
                .Extended(craft)
        );
    }

    [Fact]
    public void Extended_AnswersTheEffectItself()
    {
        var effect = new InList<int>(new List<int>());
        Assert.Same(
            effect,
            new NoExtending()
                .Extended(effect)
        );
    }

    [Fact]
    public void Extended_AnswersTheTriggerItself()
    {
        var trigger = new WrittenLine(new List<string>(), "written");
        Assert.Same(
            trigger,
            new NoExtending()
                .Extended(trigger)
        );
    }

    [Fact]
    public void Extended_AnswersTheFlowItself()
    {
        var flow = new OneToThree();
        Assert.Same(
            flow,
            new NoExtending()
                .Extended(flow)
        );
    }
}
