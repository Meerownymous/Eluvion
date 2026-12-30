using Xunit;

namespace Orders.Tests.Readme;

/// <summary>Names on the outcome labels in the README's pictures.</summary>
public sealed class PictureOutcomes() : TheoryData<string>(new PictureLabels("outcome"));
