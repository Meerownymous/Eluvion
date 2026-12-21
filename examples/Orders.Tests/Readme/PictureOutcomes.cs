using Xunit;

namespace Orders.Tests.Readme;

/// <summary>The names on the outcome labels of the pictures of the README.</summary>
public sealed class PictureOutcomes() : TheoryData<string>(
    new PictureLabels("outcome")
);
