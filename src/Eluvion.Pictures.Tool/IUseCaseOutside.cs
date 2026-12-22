using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Eluvion.Pictures.Tool;

/// <summary>What reaches the rings of a use case from outside it.</summary>
public interface IUseCaseOutside
{
    /// <summary>What the expressions of a ring do with the parameters of the use case, nearest the given namespace.</summary>
    IReadOnlyList<Touch> Of(IEnumerable<ExpressionSyntax> made, IReadOnlyDictionary<string, string> parameters, string home = "");

    /// <summary>What the seed made by the given expression is built from: each parameter of its class, with the fields of a record.</summary>
    IReadOnlyList<Part> Built(ExpressionSyntax seed, string home);

    /// <summary>The conditions a use case is verified against, in their order.</summary>
    IReadOnlyList<Condition> Conditions(IEnumerable<ExpressionSyntax> conditions, string home);
}
