using Eluvion.Seed;

namespace Eluvion.Pictures;

/// <summary>The smarts that picture a use case.</summary>
public static class PicturedSmarts
{
    /// <summary>The use case, pictured under the given title into the folder that ELUVION_PICTURES names.</summary>
    public static ISeed<T> Pictured<T>(this ISeed<T> useCase, string title) => new Pictured<T>(title, useCase);
}
