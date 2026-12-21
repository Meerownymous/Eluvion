using Eluvion.Seed;
using Eluvion.Extend;

namespace Eluvion.Pictures.Tests;

/// <summary>The given value as a picture writes it, recorded as what a step yielded.</summary>
public sealed class RecordedValue(object value) : SeedEnvelope<string>(
    new AsSeed<string>(() => Written(value))
)
{
    private static async Task<string> Written(object value)
    {
        var folder = await new TempFolder()
            .Yield();
        await new PictureRecording("values", folder)
            .Record(
                new Passage(typeof(Doubled), Deed.Yielded, value)
            );
        return (
            await new WrittenPicture(folder)
                .Yield()
        ).Passages[0].Value;
    }
}
