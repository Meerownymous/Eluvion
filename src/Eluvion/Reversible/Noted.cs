namespace Eluvion.Reversible;

/// <summary>A value a section has reached, and what it would take back from here.</summary>
public sealed record Noted<T>(T Value, ITrigger Reversal);
