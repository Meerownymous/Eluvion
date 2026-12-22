using Tonga.Text;

namespace Eluvion.Pictures.Tool;

/// <summary>The name of the environment variable that names the folder a test run writes its pictures into.</summary>
public sealed class FolderVariableText() : TextEnvelope(() => FOLDER_VARIABLE)
{
    private const string FOLDER_VARIABLE = "ELUVION_PICTURES";
}
