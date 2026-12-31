using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Tonga.Enumerable;

namespace Eluvion.Pictures.Tool;

/// <summary>Local variables of a class that get a new branch, each with its name and the interface of a branch.</summary>
public sealed class OpenedBranches(ClassDeclarationSyntax declared) : EnumerableEnvelope<(string Name, TypeSyntax Written)>(
    declared.DescendantNodes()
        .OfType<VariableDeclaratorSyntax>()
        .Where(local =>
            new MemberCalls(local.DescendantNodes())
                .Any(call => call.Name == "NewBranch")
        ).AsMapped(local => (local.Identifier.Text, SyntaxFactory.ParseTypeName("IBranch")))
);
