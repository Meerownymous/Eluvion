namespace SocialNetwork.UseCases;

/// <summary>Outcome when a request can't be accepted as it is, with the reason.</summary>
public sealed record Unacceptable(string Reason);
