using Xunit;

namespace Orders.Tests.Readme;

/// <summary>Names on the step labels in the README's pictures.</summary>
public sealed class PictureSteps() : TheoryData<string>(new PictureLabels("step"));
