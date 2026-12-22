using Microsoft.CodeAnalysis.CSharp;
using Tonga.Text;

namespace Eluvion.Pictures.Tool;

/// <summary>The given name of a class without its namespace and its arguments: <c>Wish</c> of <c>PostTagging.Wish</c>.</summary>
public sealed class BareClassName(string className) : TextEnvelope(() =>
    new MadeClassAnswer()
        .Of(
            SyntaxFactory.ParseTypeName(className)
        )
);
