using System.Text.Json.Nodes;
using Eluvion.Effect;
using Eluvion.Watch;

namespace Eluvion.Pictures;

/// <summary>A watch that adds each passage to the given passages of a picture as one object: the step, what it did, and its value.</summary>
public sealed class InPicture(JsonArray passages) : EffectEnvelope<Passage>(passage =>
    passages.Add(
        Noted(passage)
    )
)
{
    private static JsonObject Noted(Passage passage) =>
        new()
        {
            ["step"] = new ClassLabel()
                .Written(passage.Step)
                .SelectMany(new BareLabel().Written)
                .First(),
            ["type"] = new ClassLabel()
                .Written(passage.Step)
                .SelectMany(new QualifiedLabel().Written)
                .First(),
            ["deed"] = passage.Deed.ToString(),
            ["value"] = new FirstLabel(
                new ThrownLabel(),
                new ValueLabel()
            ).Written(passage.Value)
                .First()
        };
}
