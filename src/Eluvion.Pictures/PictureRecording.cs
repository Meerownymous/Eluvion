using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Eluvion.Watch;

namespace Eluvion.Pictures;

/// <summary>Recording that writes the passages of a run as a picture with this title, but only if a folder is named.</summary>
public sealed class PictureRecording : RecordingEnvelope
{
    /// <summary>Recording of a picture with this title, written to the folder that ELUVION_PICTURES names.</summary>
    public PictureRecording(string title)
        : this(
            title,
            new PicturesFolder().Value()
        )
    { }

    /// <summary>Recording of a picture with this title, written to this folder, or nowhere if its name is empty.</summary>
    public PictureRecording(string title, string folder)
        : this(title, folder, new Lazy<string>(() => Path.Combine(folder, $"{Guid.NewGuid()}.json")))
    { }

    private PictureRecording(string title, string folder, Lazy<string> path) : base(async passage =>
    {
        if (folder.Length > 0)
        {
            Directory.CreateDirectory(folder);
            await using var picture = new FileStream(path.Value, FileMode.OpenOrCreate, FileAccess.Write);
            var end = $"{Environment.NewLine}  ]{Environment.NewLine}}}";
            var begun = picture.Length > 0;
            picture.Seek(begun ? -end.Length : 0, SeekOrigin.End);
            await picture.WriteAsync(
                Encoding.UTF8.GetBytes($"{(begun ? $",{Environment.NewLine}" : OpeningUpToPassages(title))}{IndentedEntry(passage)}{end}")
            );
        }
    })
    { }

    private static string OpeningUpToPassages(string title) =>
        $"{{{Environment.NewLine}  \"title\": {JsonValue.Create(title).ToJsonString(Indented())},{Environment.NewLine}  \"passages\": [{Environment.NewLine}";

    private static string IndentedEntry(Passage passage) =>
        $"    {PassageAsJson(passage).ToJsonString(Indented()).Replace(Environment.NewLine, $"{Environment.NewLine}    ")}";

    private static JsonSerializerOptions Indented() => new() { WriteIndented = true };

    private static JsonObject PassageAsJson(Passage passage) =>
        new()
        {
            ["step"] = new BareLabel(new VerbatimTextLabel())
                .Written(passage.Step)
                .First(),
            ["type"] = new QualifiedLabel(new VerbatimTextLabel())
                .Written(passage.Step)
                .First(),
            ["deed"] = passage.Deed.ToString(),
            ["value"] = new FirstLabel(new ThrownLabel(), new ValueLabel())
                .Written(passage.Value)
                .First()
        };
}
