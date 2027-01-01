# ELV26_ScatteredPart: The parts of an input or an outcome are nested in it

| Tolerant | Harsh |
| --- | --- |
| warning | error |

A part that is declared elsewhere usually belongs to something else as well. If that needs one more value, your caller
gets it too. If the part is nested, you see where it belongs, and it only changes with its owner.

```csharp
// Breaks the rule: OrderLine is declared in another file
public sealed record Placed(Guid Id, OrderLine[] Lines);

// Follows it, inside the use case Ordering
public sealed record Placed(Guid Id, Placed.Line[] Lines)
{
    public sealed record Line(string Title);
}
```

The rule looks at the nested input and the nested outcome of a use case. It follows their public properties and
fields at any depth. [ELV25_ForeignRecord](ELV25_ForeignRecord.md) says what counts as a use case.

## If the names collide

In C#, a record can't have a property and a nested record with the same name. `Placed(Placed.Address Address)` doesn't
compile. Name one of them more precisely, such as `DeliveryAddress`.

## What passes

- Enums, plain values, and everything from the SDK, from a package or from another project
- A record without values
- A generic container of your own, such as `Listed<Placed.Line>`

## What the rule can't see

- A class or an interface that isn't a record
- What a record inherits from a base record
- Every case of a union but the first
