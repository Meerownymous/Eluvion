using Eluvion.Effect;
using Eluvion.Trigger;
using Xunit;

namespace Eluvion.Tests.Effect;

public sealed class TriggerAsEffectTests
{
    [Fact]
    public async Task Act_FiresTheTrigger()
    {
        var fired = new List<string>();
        await new TriggerAsEffect<int>(new AsTrigger(() => fired.Add("fired")))
            .Act(1);
        Assert.Equal(["fired"], fired);
    }
}
