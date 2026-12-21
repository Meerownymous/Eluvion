using System.Collections;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Eluvion.Pictures.Tool;

/// <summary>Every use case in the given sources, a class that hands its chain to UseCaseEnvelope, as the rings of that chain.</summary>
public sealed class UseCaseChains(IEnumerable<SyntaxTree> trees, IReadOnlyDictionary<string, Doc> docs, ILookup<string, TypeDeclarationSyntax> declarations) : IReadOnlyDictionary<string, Chain>
{
    /// <summary>Every use case in the given sources, what its rings take from outside read from the same sources.</summary>
    public UseCaseChains(IEnumerable<SyntaxTree> trees, IReadOnlyDictionary<string, Doc> docs) : this(
        trees,
        docs,
        new SourceDeclarations(trees)
    )
    { }

    private sealed record Declared(ClassDeclarationSyntax Class, InvocationExpressionSyntax Chain);

    // every use case of the sources by the name of its class, the first of each name counting; its rings are read when it is asked
    private readonly Lazy<Dictionary<string, Declared>> declared = new(() => UseCases(trees));

    public Chain this[string key] =>
        TryGetValue(key, out var chain) ? chain : throw new KeyNotFoundException(key);

    public IEnumerable<string> Keys =>
        declared.Value.Keys;

    public IEnumerable<Chain> Values =>
        Keys.Select(key => this[key]);

    public int Count =>
        declared.Value.Count;

    public bool ContainsKey(string key) =>
        declared.Value.ContainsKey(key);

    public bool TryGetValue(string key, out Chain value)
    {
        value = declared.Value.TryGetValue(key, out var useCase) ? Read(useCase) : new Chain([], [], [], []);
        return ContainsKey(key);
    }

    public IEnumerator<KeyValuePair<string, Chain>> GetEnumerator() =>
        Keys.Select(key => new KeyValuePair<string, Chain>(key, this[key]))
            .GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    private static Dictionary<string, Declared> UseCases(IEnumerable<SyntaxTree> trees) =>
        trees.SelectMany(tree =>
            tree.GetRoot()
                .DescendantNodes()
                .OfType<ClassDeclarationSyntax>()
        ).SelectMany(declared =>
            Envelopes(declared)
                .SelectMany(envelope =>
                    envelope.ArgumentList.Arguments
                        .Take(1)
                ).Select(argument => Unwrapped(argument.Expression))
                .OfType<InvocationExpressionSyntax>()
                .Take(1)
                .Select(chain => (Name: declared.Identifier.Text, UseCase: new Declared(declared, chain)))
        ).GroupBy(useCase => useCase.Name)
            .ToDictionary(
                group => group.Key,
                group =>
                    group.First()
                        .UseCase
            );

    // the rings of the declared use case, what it takes from outside and what it can yield
    private Chain Read(Declared useCase) =>
        Rings(
            useCase.Chain,
            Parameters(useCase.Class),
            new NamespaceText(useCase.Class)
                .Text(),
            Yields(useCase.Class),
            Wished(useCase.Class)
        );

    // the UseCaseEnvelope the class wears and hands its chain
    private static IEnumerable<PrimaryConstructorBaseTypeSyntax> Envelopes(ClassDeclarationSyntax declared) =>
        declared.ChildNodes()
            .OfType<BaseListSyntax>()
            .SelectMany(list => list.Types)
            .OfType<PrimaryConstructorBaseTypeSyntax>()
            .Where(listed =>
                listed.ChildNodes()
                    .OfType<GenericNameSyntax>()
                    .Any(envelope => envelope.Identifier.Text == "UseCaseEnvelope")
            );

    // every value the use case can yield: the cases of the union it hands out, or its one type
    private static IReadOnlyList<string> Yields(ClassDeclarationSyntax declared) =>
        Envelopes(declared)
            .SelectMany(envelope =>
                envelope.ChildNodes()
                    .OfType<GenericNameSyntax>()
            ).SelectMany(envelope =>
                envelope.TypeArgumentList.Arguments
                    .TakeLast(1)
            ).Take(1)
            .SelectMany(yielded =>
                new[] { yielded }
                    .OfType<GenericNameSyntax>()
                    .Where(union => union.Identifier.Text == "OneOf")
                    .SelectMany(union => union.TypeArgumentList.Arguments)
                    .DefaultIfEmpty(yielded)
            ).Select(each =>
                new WrittenAnswer()
                    .Of(each)
            ).ToList();

    // the wish the use case hands its chain the seed of, as its type is written, where it is a use case of a wish
    private static IEnumerable<string> Wished(ClassDeclarationSyntax declared) =>
        Envelopes(declared)
            .SelectMany(envelope =>
                envelope.ChildNodes()
                    .OfType<GenericNameSyntax>()
            ).Where(envelope => envelope.TypeArgumentList.Arguments.Count > 1)
            .Select(envelope => $"{envelope.TypeArgumentList.Arguments[0]}")
            .Take(1);

    // the parameters of the use case's constructor, by name, each with its type
    private static Dictionary<string, string> Parameters(ClassDeclarationSyntax declared) =>
        declared.ChildNodes()
            .OfType<ParameterListSyntax>()
            .SelectMany(list => list.Parameters)
            .SelectMany(parameter =>
                parameter.ChildNodes()
                    .OfType<TypeSyntax>()
                    .Select(written => (parameter.Identifier.Text, written.ToString()))
            ).ToDictionary();

    // the chain the primary constructor hands to UseCaseEnvelope, its lambda, its await and its Yield left off
    private static ExpressionSyntax Unwrapped(ExpressionSyntax expression) =>
        new[] { expression }
            .OfType<LambdaExpressionSyntax>()
            .Select(lambda => lambda.ExpressionBody)
            .OfType<ExpressionSyntax>()
            .Concat(
                new[] { expression }
                    .OfType<AwaitExpressionSyntax>()
                    .Select(awaited => awaited.Expression)
            ).Select(Unwrapped)
            .Concat(
                Called(expression)
                    .Where(call => call.Name == "Yield")
                    .Select(call => call.On)
            ).DefaultIfEmpty(expression)
            .First();

    // the given expression where it is a call on a member of what stands before it: the name of the member, the call,
    // the "." it is called by, and what it is called on
    private static IEnumerable<(string Name, InvocationExpressionSyntax Call, SyntaxToken Dot, ExpressionSyntax On)> Called(ExpressionSyntax expression) =>
        new[] { expression }
            .OfType<InvocationExpressionSyntax>()
            .SelectMany(call =>
                call.ChildNodes()
                    .OfType<MemberAccessExpressionSyntax>()
                    .Select(access => (access.Name.Identifier.Text, call, access.OperatorToken, access.Expression))
            );

    // the calls of a chain from its seed outwards; the chain begins where no call is made on a member, or where a
    // value is made a seed
    private static IEnumerable<(string Name, InvocationExpressionSyntax Call, SyntaxToken Dot, ExpressionSyntax On)> Steps(ExpressionSyntax chain) =>
        Called(chain)
            .Where(call => call.Name != "AsSeed")
            .SelectMany(call =>
                Steps(call.On)
                    .Append(call)
            );

    // the seed of a chain: the expression its first call is made on, or a value made a seed
    private static ExpressionSyntax Seed(ExpressionSyntax chain) =>
        Called(chain)
            .Where(call => call.Name != "AsSeed")
            .Select(call => Seed(call.On))
            .DefaultIfEmpty(chain)
            .First();

    private Chain Rings(
        ExpressionSyntax chain,
        IReadOnlyDictionary<string, string> parameters,
        string home,
        IReadOnlyList<string> yields,
        IEnumerable<string> wished
    )
    {
        var wish = wished.ToList();
        return wish.Count > 0
            ? Rings(
                chain,
                // the seed a use case of a wish hands its chain is the wish made a seed, as Yield makes it
                SyntaxFactory.ParseExpression("wish.AsSeed()"),
                $"{Seed(chain)}",
                new Dictionary<string, string>(parameters) { ["wish"] = wish[0] },
                home,
                yields
            )
            : Rings(
                chain,
                Seed(chain),
                "await "
                + new LaidText(
                    Seed(chain)
                ).Text(),
                parameters,
                home,
                yields
            );
    }

    private Chain Rings(
        ExpressionSyntax chain,
        ExpressionSyntax head,
        string headCode,
        IReadOnlyDictionary<string, string> parameters,
        string home,
        IReadOnlyList<string> yields
    )
    {
        var asSeed = Called(head)
            .Any(call => call.Name == "AsSeed");
        var seedName = new[] { head }
            .OfType<ObjectCreationExpressionSyntax>()
            .Select(made =>
                new MadeClassAnswer()
                    .Of(made.Type)
            ).Concat(
                Called(head)
                    .Select(call => call.On.ToString())
            ).Append(
                head.ToString()
            ).First();
        var rings = new List<Ring>
        {
            Touching(
                Ring(
                    seedName,
                    "seed",
                    headCode,
                    asSeed ? ".AsSeed()" : seedName
                ),
                [head],
                parameters,
                home
            )
        };
        var built = new SeedParts(declarations, head, home, parameters)
            .ToList();
        if (built.Count > 0) rings[0] = rings[0] with { Parts = built };
        var section = new List<int>();
        foreach (var (name, call, dot, _) in Steps(chain))
        {
            var args = call.ArgumentList.Arguments.Select(argument => argument.Expression)
                .ToList();
            // the call as the source lays it out, from its "." on
            var code = new LaidText(call, dot)
                .Text();
            var ring = name switch
            {
                // a craft with the answer it gives otherwise is a ring of the craft, as a plain one is
                "Craft" or "CraftOrElse" => [
                    Ring(
                        Named(args[0]),
                        "craft",
                        code
                    )
                ],
                "Effect" => [
                    Ring(
                        Named(args[0]),
                        "effect",
                        code
                    )
                ],
                "Trigger" => [
                    Ring(
                        Named(args[0]),
                        "trigger",
                        code
                    )
                ],
                "Spread" or "Drained" or "Matching" => [
                    Ring(name, "flow", code)
                ],
                // the refusals and the steps after them run inside one CraftSwitch, so a run passes the ring as that
                "VerifiedAgainst" => [
                    Ring(name, "craft", code) with
                    {
                        Step = "CraftSwitch",
                        Conditions = new VerifiedConditions(declarations, args, home)
                            .ToList()
                    }
                ],
                "AtLeast" => [
                    Ring("AtLeast", "effect", code) with
                    {
                        Branches = args.Skip(1)
                            .Select(Named)
                            .ToList()
                    }
                ],
                _ => new List<Ring>()
            };
            if (name == "Effect" && args.Count > 1)
                ring = ring.Select(effect =>
                    effect with
                    {
                        Back = Named(args[1]),
                        BackDoc = docs.GetValueOrDefault(
                            Named(args[1]),
                            new Doc()
                        )
                    }
                ).ToList();
            if (name is "Reversible" or "Settled")
                rings[^1] = rings[^1] with { After = code };
            // a reversible section runs from the ring behind its Reversible to the ring ahead of its Settled; a Settled
            // without an open Reversible finishes a verified section, which is no reversible one
            if (name == "Reversible")
                section.Add(rings.Count);
            if (name == "Settled" && section.Count % 2 == 1)
                section.Add(rings.Count - 1);
            rings.AddRange(
                ring.Select(made => Touching(made, args, parameters, home))
            );
        }
        return new Chain(
            rings,
            // every class the chain makes, from the seed outwards, refusals and values included
            chain.DescendantNodesAndSelf()
                .OfType<ObjectCreationExpressionSyntax>()
                .Select(made =>
                    new MadeClassAnswer()
                        .Of(made.Type)
                ).Distinct()
                .ToList(),
            section,
            yields
        );
    }

    // the ring, with what the given expressions it is made of take from outside the use case
    private Ring Touching(Ring ring, IEnumerable<ExpressionSyntax> made, IReadOnlyDictionary<string, string> parameters, string home) =>
        new RingTouches(declarations, made, parameters, home)
            .ToList() is { Count: > 0 } touches
                ? ring with { Touches = touches }
                : ring;

    private Ring Ring(string name, string kind, string code) => Ring(name, kind, code, name);

    private Ring Ring(string name, string kind, string code, string described) =>
        new(
            name,
            kind,
            code,
            docs.GetValueOrDefault(described, new Doc()),
            new Doc(),
            [],
            [],
            [],
            []
        );

    // the class a step is made of, where it is made in place; the step as it stands otherwise
    private static string Named(ExpressionSyntax expression) =>
        new[] { expression }
            .OfType<ObjectCreationExpressionSyntax>()
            .Select(made =>
                new MadeClassAnswer()
                    .Of(made.Type)
            ).Append(
                expression.ToString()
            ).First();
}
