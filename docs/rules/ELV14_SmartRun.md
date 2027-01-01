# ELV14_SmartRun: A smart only wraps

| Tolerant | Harsh |
| --- | --- |
| warning | error |

A smart is an extension method that extends or returns an interface of Eluvion. If it runs what it wraps, the work
happens while the chain is still being built. [A smart only wraps](../design-rules.md#a-smart-only-wraps) gives the
reasons.

```csharp
// Breaks the rule
public static Task<string> Ran(this ISeed<string> seed) =>
    seed.Yield();
```

## What it reports

Inside a smart, every `await` and every call that runs the object it is called on: `Yield`, `Outcome`, `Act`, `Fire`,
`Holds`, and `Value` on a scalar of Tonga.

## What passes

- A lambda, an anonymous method and a local function inside the smart
- Every method that isn't a smart
- `.Yield(…)` with an answer for each case of a `OneOf`
