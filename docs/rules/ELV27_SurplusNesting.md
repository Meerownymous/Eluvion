# ELV27_SurplusNesting: A use case shows only its input and its outcome

| Tolerant | Harsh |
| --- | --- |
| warning | error |

Two nested records tell a reader what goes in and what comes out. With a third one, the reader has to find out which of
them is the outcome.

```csharp
// Breaks the rule: Line is only a part of Placed
public sealed class Ordering : IUseCase<Ordering.Wish, Ordering.Placed>
{
    public sealed record Wish(string[] Titles);
    public sealed record Placed(Line[] Lines);
    public sealed record Line(string Title);
}
```

| What is nested | Where it belongs |
| --- | --- |
| a part of the input or of the outcome | in the record that contains it, as `Placed.Line` |
| a refusal, such as `SoldOut` | in a file of its own, because several use cases may refuse for the same reason |
| a helper | in the use case, but private |

[ELV25_ForeignRecord](ELV25_ForeignRecord.md) says what counts as a use case.

## What passes

- An enum
- Everything private or protected
- What a generic decorator or a test project nests

## What the rule can't see

A refusal that is nested in the outcome instead of the use case.
