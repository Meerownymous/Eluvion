using Tonga.Text;

namespace Eluvion.Pictures.Tool;

/// <summary>Name of the environment variable for the folder where a test run writes its pictures.</summary>
public sealed class FolderVariable() : TextEnvelope(() => FOLDER_VARIABLE)
{
    private const string FOLDER_VARIABLE = "ELUVION_PICTURES";
}
