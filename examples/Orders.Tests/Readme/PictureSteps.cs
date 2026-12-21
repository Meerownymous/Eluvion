using Xunit;

namespace Orders.Tests.Readme;

/// <summary>The names on the step labels of the pictures of the README.</summary>
public sealed class PictureSteps() : TheoryData<string>(
    new PictureLabels("step")
);
