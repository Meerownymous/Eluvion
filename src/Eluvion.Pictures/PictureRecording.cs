using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Eluvion.Extend;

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

    private readonly JsonSerializerOptions indented = new() { WriteIndented = true };

    // the lines that close the picture, which every later passage writes anew after itself
    private readonly string end = $"{Environment.NewLine}  ]{Environment.NewLine}}}";

    // the file of the picture, begun with the first passage and extended at its end by every later one
    private readonly Lazy<string> path = new(() => Path.Combine(folder, $"{Guid.NewGuid()}.json"));

    public Task Record(Passage passage) =>
        folder.Length == 0
            ? Task.CompletedTask
            : Written(passage);

    private async Task Written(Passage passage)
    {
        Directory.CreateDirectory(folder);
        await using var picture = new FileStream(path.Value, FileMode.OpenOrCreate, FileAccess.Write);
        var begun = picture.Length > 0;
        picture.Seek(begun ? -end.Length : 0, SeekOrigin.End);
        await picture.WriteAsync(
            Encoding.UTF8.GetBytes(
                $"{(begun ? $",{Environment.NewLine}" : Head())}{Entry(passage)}{end}"
            )
        );
    }

    // the opening of the picture up to its first passage, its title written as JSON writes it
    private string Head() =>
        $"{{{Environment.NewLine}  \"title\": {JsonValue.Create(title).ToJsonString(indented)},{Environment.NewLine}  \"passages\": [{Environment.NewLine}";

    // the passage as an entry of the list of passages, indented under it
    private string Entry(Passage passage) =>
        $"    {Noted(passage).ToJsonString(indented).Replace(Environment.NewLine, $"{Environment.NewLine}    ")}";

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
