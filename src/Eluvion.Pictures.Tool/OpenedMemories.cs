using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Tonga.Enumerable;

namespace Eluvion.Pictures.Tool;

/// <summary>Local variables of a class that get a new branch or a recall, each with its name and its interface.</summary>
public sealed class OpenedMemories(ClassDeclarationSyntax declared) : EnumerableEnvelope<(string Name, TypeSyntax Written)>(
    declared.DescendantNodes()
        .OfType<VariableDeclaratorSyntax>()
        .SelectMany(local =>
            new MemberCalls(
                local.ChildNodes()
                    .OfType<EqualsValueClauseSyntax>()
                    .Select(opened => opened.Value)
            ).SelectMany(call => InterfaceOrNone(call.Name))
                .AsMapped(opened => (local.Identifier.Text, SyntaxFactory.ParseTypeName(opened)))
        )
)
{
    private static string[] InterfaceOrNone(string method) =>
        method switch
        {
            "NewBranch" => ["IBranch"],
            "Recall" => ["IRecall"],
            _ => []
        };
}
