namespace Timelines.UseCases.Posts;

/// <summary>Kind of thing that a post remembers.</summary>
public enum PostKind
{
    /// <summary>Place, with its name as the content.</summary>
    Place,

    /// <summary>Link, with an absolute web address as the content.</summary>
    Link,

    /// <summary>Text, which may be empty if the post has attachments.</summary>
    Text
}
