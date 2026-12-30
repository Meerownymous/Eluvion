using Eluvion.Misc;
using Tonga.Scalar;

namespace Eluvion.Pictures;

/// <summary>Folder for the pictures from the environment variable ELUVION_PICTURES, or an empty text if it names none.</summary>
public sealed class PicturesFolder() : ScalarEnvelope<string>(
    new NullFallback<string>(
        () => Environment.GetEnvironmentVariable(FOLDER_VARIABLE),
        () => ""
    )
)
{
    private const string FOLDER_VARIABLE = "ELUVION_PICTURES";
}
