using Eluvion.Fact;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Eluvion.Pictures.Tool;

/// <summary>Whether the only return of a block writes its whole chain, from the seed of the lambda to the last step.</summary>
public sealed class ShowsWholeChain() : FactEnvelope<BlockSyntax>(
    block =>
        block.DescendantNodes(node => node is not LambdaExpressionSyntax)
            .OfType<ReturnStatementSyntax>()
            .Count() == 1 &&
        block.Statements
            .OfType<ReturnStatementSyntax>()
            .SelectMany(returned => returned.ChildNodes())
            .OfType<ExpressionSyntax>()
            .Any(chain => StartsAtSeed(block, chain) && CreatesItsSteps(block, chain)),
    nameof(ShowsWholeChain)
)
{
    private static bool StartsAtSeed(BlockSyntax block, ExpressionSyntax chain) =>
        block.Ancestors()
            .Take(1)
            .SelectMany(lambda => lambda.DescendantNodes(node => node != block))
            .OfType<ParameterSyntax>()
            .Any(seed =>
                new ChainCalls(chain)
                    .Take(1)
                    .Any(call => $"{call.On}" == seed.Identifier.Text)
            );

    private static bool CreatesItsSteps(BlockSyntax block, ExpressionSyntax chain) =>
        !new ChainCalls(chain)
            .SelectMany(call => new HandedExpressions(call))
            .Any(step =>
                block.DescendantNodes()
                    .OfType<VariableDeclaratorSyntax>()
                    .Any(local => local.Identifier.Text == $"{step}")
            );
}
