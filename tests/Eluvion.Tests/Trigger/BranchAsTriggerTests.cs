using Eluvion.Seed;
using Eluvion.Trigger;
using Xunit;

namespace Eluvion.Tests.Trigger;

public sealed class BranchAsTriggerTests
{
    [Fact]
    public async Task FiresTheTriggerTheConditionPicks()
    {
        var fired = new List<string>();
        await new BranchAsTrigger(() => true, new AsTrigger(() => fired.Add("true")), new AsTrigger(() => fired.Add("false")))
            .Fire();
        Assert.Equal(["true"], fired);
    }

    [Fact]
    public async Task FiresTheOtherTriggerWhereItDoesNot()
    {
        var fired = new List<string>();
        await new BranchAsTrigger(() => false, new AsTrigger(() => fired.Add("true")), new AsTrigger(() => fired.Add("false")))
            .Fire();
        Assert.Equal(["false"], fired);
    }

    [Fact]
    public async Task AsksTheConditionAtEveryFire()
    {
        var fired = new List<string>();
        var holds = true;
        var trigger = new BranchAsTrigger(() => holds, new AsTrigger(() => fired.Add("true")), new AsTrigger(() => fired.Add("false")));
        await trigger.Fire();
        holds = false;
        await trigger.Fire();
        Assert.Equal(["true", "false"], fired);
    }

    [Fact]
    public async Task GoesWhereverATriggerGoes()
    {
        var fired = new List<string>();
        await new AsSeed<int>(1)
            .Trigger(
                new BranchAsTrigger(() => false, new AsTrigger(() => fired.Add("true")), new AsTrigger(() => fired.Add("false")))
            ).Yield();
        Assert.Equal(["false"], fired);
    }
}
