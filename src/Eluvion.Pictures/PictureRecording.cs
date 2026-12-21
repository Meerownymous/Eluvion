using System.Text.Json;
using System.Text.Json.Nodes;
using Eluvion.Watch;

namespace Eluvion.Pictures;

/// <summary>A recording that writes the passages of a run as a picture under the given title, into a folder where one is named.</summary>
public sealed class PictureRecording(string title, string folder) : IRecording
{
    /// <summary>A recording of a picture under the given title, written into the folder that ELUVION_PICTURES names.</summary>
    public PictureRecording(string title)
        : this(
            title,
            new PicturesFolderScalar()
                .Value()
        )
    { }

    private readonly JsonArray passages = [];

    // the file of the picture, one for every passage of the run, written anew as each passage comes
    private readonly Lazy<string> path = new(() => Path.Combine(folder, $"{Guid.NewGuid()}.json"));

    public Task Record(Passage passage) =>
        folder.Length == 0
            ? Task.CompletedTask
            : Written(passage);

    private async Task Written(Passage passage)
    {
        passages.Add(
            Noted(passage)
        );
        Directory.CreateDirectory(folder);
        await File.WriteAllTextAsync(
            path.Value,
            new JsonObject { ["title"] = title, ["passages"] = passages.DeepClone() }
                .ToJsonString(new JsonSerializerOptions { WriteIndented = true })
        );
    }

    // the passage as the picture keeps it: its step by name and full name, its deed and its value
    private static JsonObject Noted(Passage passage) =>
        new()
        {
            ["step"] = new BareLabel(new VerbatimTextLabel())
                .Written($"{passage.Step}")
                .First(),
            ["type"] = new QualifiedLabel(new VerbatimTextLabel())
                .Written($"{passage.Step}")
                .First(),
            ["deed"] = passage.Deed.ToString(),
            ["value"] = new FirstLabel(
                new ThrownLabel(),
                new ValueLabel()
            ).Written(passage.Value)
                .First()
        };
}
