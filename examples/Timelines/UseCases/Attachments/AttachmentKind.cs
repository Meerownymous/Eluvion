namespace Timelines.UseCases.Attachments;

/// <summary>Kind of an attachment.</summary>
public enum AttachmentKind
{
    /// <summary>Photo, with an image as its raw data.</summary>
    Photo,

    /// <summary>File, with anything but an image as its raw data.</summary>
    File
}
