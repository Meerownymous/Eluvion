# ELV25_ForeignRecord: A use case declares its own input and outcome

| Tolerant | Harsh |
| --- | --- |
| warning | error |

If you open a use case, you want to see what goes in and what comes out. A record that several use cases share has to
carry what all of their callers need together. Each caller then gets more than it asked for, and a change for one
changes the others too.

```csharp
// Breaks the rule: both records are declared elsewhere
public sealed class Ordering : IUseCase<OrderRequest, Order> { }

// Follows it
public sealed class Ordering
    : IUseCase<Ordering.Wish, OneOf<Ordering.Placed, SoldOut>>
{
    public sealed record Wish(string Title);
    public sealed record Placed(Guid Id);
}
```

[ELV26_ScatteredPart](ELV26_ScatteredPart.md) and [ELV27_SurplusNesting](ELV27_SurplusNesting.md) check the same use cases. Together, the three rules leave at most two nested
records at a use case.

| Case of a union | What it is |
| --- | --- |
| the first, as in `OneOf<Placed, SoldOut>` | the outcome |
| every other one, such as `NoSuch<Guid>` | a refusal, from Replycate or with a file of its own. The three rules don't look into it |

## What counts as a use case

The rule knows `IUseCase<TWish, TOutcome>` of Eluvion, and every class that gets it from an envelope. It needs no option.
If your app has a use-case interface or a union of its own, list it in the `.editorconfig`:

```ini
[*.cs]
eluvion.use_case_interfaces = IActing
eluvion.union_types = Result
```

| Key | What it lists |
| --- | --- |
| `eluvion.use_case_interfaces` | your generic interfaces, without namespace. The last argument is the outcome, and the one before it is the wish |
| `eluvion.union_types` | your own unions, without namespace, if you don't use `OneOf` |

## What passes

- Plain values, enums, and everything from the SDK, from a package or from another project
- A record without values, such as `Deleted`, if no subclass has any
- An array, a collection or a generic container of your own, if the record in it is nested
- A generic decorator, such as `Retrying<TWish, TOutcome>`
- A decorator, if its constructor takes a use case with the same input and the same outcome. If it creates the inner use
  case itself, take that in the constructor instead.
- A test project, which has the property `IsTestProject`

## What the rule can't see

- A class or an interface that isn't a record
- An argument before the input, such as the user in `IActing<TUser, TWish, TOutcome>`
- A use case that a lambda makes, without a class of its own
- Whether the name of the outcome tells anything. `Placed` does, `Result` doesn't.
