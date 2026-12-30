using Eluvion.Seed;
using Eluvion.Watch;
using Tonga.IO;

namespace Eluvion.Pictures.Tests;

/// <summary>Value as a picture writes it, recorded as the result of a step.</summary>
public sealed class RecordedValue(object value) : SeedEnvelope<string>(new AsSeed<string>(() => Written(value)))
{
    private static async Task<string> Written(object value)
    {
        using var folder = new TempDirectory();
        await new PictureRecording("values", folder.Value().FullName)
            .Record(new Passage($"{typeof(Doubled)}", Deed.Yielded, value));
        return (
            await new WrittenPicture(folder.Value().FullName)
                .Yield()
        ).Passages[0].Value;
    }
}
