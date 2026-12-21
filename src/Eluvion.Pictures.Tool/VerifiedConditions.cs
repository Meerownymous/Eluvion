using System.Collections;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Eluvion.Pictures.Tool;

/// <summary>The conditions a use case is verified against, in their order, as the given declarations describe them.</summary>
public sealed class VerifiedConditions(ILookup<string, TypeDeclarationSyntax> declarations, IEnumerable<ExpressionSyntax> conditions, string home) : IReadOnlyList<Condition>
{
    public Condition this[int index] =>
        Read()
            .ElementAt(index);

    public int Count =>
        Read()
            .Count();

    public IEnumerator<Condition> GetEnumerator() =>
        Read()
            .GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    private IEnumerable<Condition> Read() =>
        conditions.OfType<ObjectCreationExpressionSyntax>()
            .Select(made =>
                (
                    Name: new MadeClassAnswer()
                        .Of(made.Type),
                    Classes: Class(
                        new MadeClassAnswer()
                            .Of(made.Type),
                        made.ChildNodes()
                            .OfType<ArgumentListSyntax>()
                            .Sum(arguments => arguments.Arguments.Count),
                        home
                    ).Select(declared => declared.Class)
                        .ToList()
                )
            ).Select(made =>
                new Condition(
                    made.Name,
                    // a case answers with the value its envelope is handed last
                    made.Classes
                        .SelectMany(declared =>
                            declared.ChildNodes()
                                .OfType<BaseListSyntax>()
                        ).SelectMany(list => list.Types)
                        .OfType<PrimaryConstructorBaseTypeSyntax>()
                        .Take(1)
                        .SelectMany(envelope => envelope.ArgumentList.Arguments.TakeLast(1))
                        .SelectMany(argument =>
                            argument.ChildNodes()
                                .OfType<ObjectCreationExpressionSyntax>()
                        ).Select(answer =>
                            answer.Type.ToString()
                                .Split('<')[0]
                                .Split('.')[^1]
                        ).FirstOrDefault(""),
                    made.Classes
                        .SelectMany(declared => new SummaryWords(declared))
                        .FirstOrDefault("")
                )
            );

    // the class of the given name made with the given number of arguments, the one nearest the given namespace;
    // none where the sources hold no such class
    private IEnumerable<(ClassDeclarationSyntax Class, ParameterListSyntax Parameters)> Class(string name, int arguments, string home) =>
        declarations.Nearest(name, arguments, home)
            .Take(1);
}
