namespace Eluvion.Pictures;

/// <summary>Label as pictures use it: a union by its value, a list by its count or as it comes, the rest by name.</summary>
public sealed class ValueLabel() : LabelEnvelope(value =>
    new FirstLabel(new UnionLabel(new ValueLabel()), new TextLabel(), new CountLabel(), new ArrivalLabel(), new GenericLabel(), new ReadableLabel())
        .Written(value)
);
