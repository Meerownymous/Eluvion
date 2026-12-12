using SocialNetwork.Discussion.UseCases.Posts;

namespace SocialNetwork.Tests.StandIn;

/// <summary>A post saying hello, posted on the first of January.</summary>
public static class Greeting
{
    public static Post Post(Guid postId) => new(postId, Guid.NewGuid(), "Hello", Noon.On(1));
}
