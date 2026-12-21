using Tonga.Scalar;

namespace Eluvion.Pictures;

/// <summary>The folder that the environment variable ELUVION_PICTURES names for the pictures, or an empty text where it names none.</summary>
public sealed class PicturesFolderScalar() : ScalarEnvelope<string>(() =>
    Named(
        Environment.GetEnvironmentVariable(FOLDER_VARIABLE)
    )
)
{
    private const string FOLDER_VARIABLE = "ELUVION_PICTURES";

    private static string Named(string? folder) =>
        // Environment answers null for a variable that is not set.
#pragma warning disable STRICT1016
        folder == null ? "" : folder;
#pragma warning restore STRICT1016
}
