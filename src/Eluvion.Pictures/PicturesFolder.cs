using Eluvion.Misc;
using Tonga.Scalar;

namespace Eluvion.Pictures;

/// <summary>The folder that the environment variable ELUVION_PICTURES names for the pictures, or an empty text where it names none.</summary>
public sealed class PicturesFolder() : ScalarEnvelope<string>(
    new NullFallback<string>(
        () => Environment.GetEnvironmentVariable(FOLDER_VARIABLE),
        () => ""
    )
)
{
    private const string FOLDER_VARIABLE = "ELUVION_PICTURES";
}
