namespace Eluvion.Pictures.Tool;

/// <summary>The name of the environment variable that names the folder a test run writes its pictures into.</summary>
public sealed class FolderVariableText : IText
{
    private const string FOLDER_VARIABLE = "ELUVION_PICTURES";

    public string Text() => FOLDER_VARIABLE;
}
