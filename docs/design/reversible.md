# Reversible sections — design sketch

**Status: designed, not built.** Nothing in `src/Eluvion` implements this yet. The rationale
lives in [ADR 0001](../adr/0001-reversible-sections-instead-of-transactions.md); the terms are
in [GLOSSARY.md](../../GLOSSARY.md). This file records the shape so it can be built later
without re-deciding anything.

## Two spellings

Both end in the same object and behave identically. Which reads better depends on the chain.

### As an object, placed at a `Craft` position

```csharp
await new SeedFromJson<ApproveOrder>(body)
    .Craft(new OrderFromRepo(orders))
    .Craft(new AsReversible<Order>(new ReversalFailureLogged<Order>(log))
        .Effect(new ReservedStock(ledger), new ReleasedStock(ledger))
        .Effect(new ChargedPayment(psp), new RefundedPayment(psp))
        .Trigger(new Logged("payment taken"))
        .Effect(new InAuditLog(audit), new Kept<Order>())
        .Craft(new AsApproved(approver))
        .Effect(new InOrderRepo(orders), new WithdrawnOrder(orders))
        .Settled())
    .Trigger(new Published<OrderApproved>(bus, approved))
    .Yield();
```

The section's lines sit inside the argument list of `Craft`, so their indentation is syntax
and survives any formatter. The same object can be named instead, when the chain reads better
without the nesting:

```csharp
var approval = new AsReversible<Order>(new ReversalFailureLogged<Order>(log))
    .Effect(new ReservedStock(ledger), new ReleasedStock(ledger))
    .Craft(new AsApproved(approver))
    .Settled();                                  // ICraft<Order, ApprovedOrder>

await new SeedFromJson<ApproveOrder>(body).Craft(new OrderFromRepo(orders)).Craft(approval).Yield();
```

### On the chain, through extensions

```csharp
await new SeedFromJson<ApproveOrder>(body)
    .Craft(new OrderFromRepo(orders))
    .Reversible(new ReversalFailureLogged<Order>(log))
        .Effect(new ReservedStock(ledger), new ReleasedStock(ledger))
        .Craft(new AsApproved(approver))
        .Effect(new InOrderRepo(orders), new WithdrawnOrder(orders))
    .Settled()
    .Trigger(new Published<OrderApproved>(bus, approved))
    .Yield();
```

One level, no closing bracket to balance. The indentation here is hand-written and a formatter
that normalises chained calls will flatten it to a single list — the chain still compiles and
behaves the same, it just loses the visual hierarchy. `dotnet format` leaves it alone;
ReSharper's chained-call alignment does not. For a long or nested section, prefer the object
form.

## Surface

| Type | Role |
|---|---|
| `AsReversible<TOrigin>` | Starts a section. Takes the failure effect, nothing else. |
| `IReversible<TOrigin, T>` | A section under construction. `TOrigin` stays put, `T` follows the crafts. |
| `IReversibleSeed<TOrigin, T>` | The same, entered from a chain, so that it can return to one. |
| `ReversalFailure<T>` | A value: `Origin` (the section's entry value) and `Cause`. |
| `Kept<T>` | A **Reversal** that does nothing, said out loud. |

On `IReversible<TOrigin, T>` — four methods, as on every other interface in the library:

```csharp
IReversible<TOrigin, T>      Effect(IEffect<T> fire);
IReversible<TOrigin, T>      Effect(IEffect<T> fire, IEffect<T> reversal);
IReversible<TOrigin, TNext>  Craft<TNext>(ICraft<T, TNext> craft);
ICraft<TOrigin, T>           Settled();
```

`IReversibleSeed<TOrigin, T>` carries the same three building methods and differs in one place:

```csharp
ISeed<T>                     Settled();
```

That difference is the whole reason for the second interface — a `Settled()` can only have one
return type, and C# does not overload on it. The implementation is not duplicated: the chain
variant holds the origin seed beside an `IReversible<TOrigin, T>`, forwards every building
method to it, and closes with `origin.Craft(section.Settled())`.

`Trigger` is absent from both, and comes back as a smart on each, so that the interfaces stay
at four members:

```csharp
public static IReversible<TOrigin, T> Trigger<TOrigin, T>(
    this IReversible<TOrigin, T> origin, ITrigger trigger
) => origin.Effect(new AsEffect<T>(trigger));
```

It belongs outside because a **Trigger** has no reversal and no standing of its own inside a
section (see ADR 0001): within the section it is simply an **Effect** that ignores the value,
which `AsEffect(ITrigger)` already expresses.

There is deliberately no `Yield()` on either: a section can only be run by finishing it.

## Behaviour

Forward, then mirrored backward from the break:

```
reserve, charge, store✗, UNDO store, UNDO charge, UNDO reserve      (notify never ran)
```

- Reversals run from the start of the section up to **and including** the step that failed,
  in reverse order. A step that never fired has nothing to take back.
- A step whose `Effect` carries no reversal is skipped on the way back.
- The original exception always propagates, with its type intact.
- A reversal that throws does not stop the unwind. Its exception goes to the failure effect
  as a `ReversalFailure<TOrigin>`, which fires once per failed reversal.
- `Trigger` means the same inside the section as anywhere else: it fires immediately. Work
  that should happen only if the section held goes after the section.
- Building the section runs nothing. The work starts when the surrounding chain is yielded,
  and a finished section is reusable: each run gets its own ledger.

## Requirements on the caller

- **Reversals must be idempotent.** The failing step's own reversal runs even though that step
  may have written nothing. A signature cannot enforce this.
- **The failure effect is mandatory.** Without it a failed reversal would be unreported, and
  the system is inconsistent at exactly that moment.

## Known gaps

- **No section around a fan-out.** A section drops into a `Flow` and scopes per value, but it
  cannot enclose `Spread` … `Drained`, because the cardinality crossings do not exist inside
  a section. "Import all rows or none" is therefore not expressible.
- **No absorbing.** A failure always leaves the section. "Take this part back and carry on"
  has no spelling, which is also why nesting buys nothing.
- **No atomicity.** Writes are visible while the section runs, and a reversal can fail.

## Prototype

A working prototype of the unwinding — flat form, no failure effect, no `Kept` — was built
during the design session and is not part of the repository. It confirmed the reverse order,
that the failing step's own reversal runs, and that a section stays reusable across repeated
yields because the unwinder travels in the value rather than in shared state.
