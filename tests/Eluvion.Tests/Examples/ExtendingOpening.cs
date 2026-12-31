using Eluvion.Opening;

namespace Eluvion.Tests.Examples;

/// <summary>Opening that opens as the origin and the extending it gets.</summary>
public sealed class ExtendingOpening<T>() : OpeningEnvelope<ISeed<T>, (ISeed<T> Origin, IExtending Extending)>((origin, extending) =>
    (origin, extending)
);
