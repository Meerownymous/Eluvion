namespace Timelines.UseCases.Attachments;

/// <summary>What an attachment is.</summary>
public enum AttachmentKind
{
    /// <summary>A photo, whose raw data is an image.</summary>
    Photo,

    /// <summary>A file, whose raw data is anything but an image.</summary>
    File
}
