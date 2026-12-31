# ELV1_ChainBool: No bool in a chain's value

| Tolerant | Harsh |
| --- | --- |
| warning | error |

A `bool` hands the next step a yes or no that it has to make sense of. [A count makes the
decision](../design-rules.md#a-count-makes-the-decision) shows what a chain carries instead.

```csharp
// Breaks the rule
public ISeed<bool> Checked(ISeed<bool> given) => given;

// Follows it: the fact asks, and the flow has 0..n values
flow.Matching(new InStock())
```

The rule asks the compiler for the interfaces of Eluvion, so it doesn't matter how something is named.

## What it reports

- `bool` as a type argument of an interface of Eluvion, such as `ISeed<bool>` or `ICraft<T, bool>`
- A step whose envelope yields a `bool`
- A step built in place with such a type

## What passes

- A `bool` inside a method of a step
- A `Func<bool>` that you pass to a branching step
- An `IFact<bool>`
