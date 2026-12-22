using Microsoft.CodeAnalysis;

namespace Eluvion.Pictures.Tool;

/// <summary>C# sources.</summary>
public interface ISources
{
    /// <summary>Every source, parsed.</summary>
    IEnumerable<SyntaxTree> Trees();
}
