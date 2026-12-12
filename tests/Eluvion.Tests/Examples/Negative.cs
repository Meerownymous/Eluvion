using Eluvion.Craft;

namespace Eluvion.Tests.Examples;

/// <summary>A case that answers "negative" for a number below zero.</summary>
public sealed class Negative() : CaseEnvelope<int, string>(number => number < 0, _ => "negative");
