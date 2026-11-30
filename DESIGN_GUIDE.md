# Eluvion Use Case Design – Compact LLM Guide

## Core Model

A use case is a **linear flow of objects**.

Seed → Craft → Craft → Effect → Trigger → Yield

No:
- if
- bool
- null

All logic is expressed via **data transformation + cardinality**.

---

## Step Semantics

### Craft

Pure transformation or selection.

- Transform: T → T'
- Select: T → 0..1 T
- Expand: T → 0..n T'

---

### Effect

T → T

- performs side effects (DB, cache)
- does NOT change the flow value
- must describe resulting state

Example:
.Effect(new InRepo<Post>(repo))

---

### Trigger

T → T

- external reactions (events, notifications)
- no data change

Example:
.Trigger(PublishedPostCreated)

---

### Seed

() → T

Entry into the flow.

---

## Cardinality = Logic

No booleans.

- if → 0..1 result
- optional → 0..1
- collection → n

Cardinality lives in the type, not in a flag:

- ISeed<T>       → exactly one value
- IFlow<T>       → 0..n values, the chain runs once per value
- IOptional<T>   → 0..1 value

Crossing between them is explicit:

- Spread     : ISeed<IEnumerable<T>> → IFlow<T>
- FirstOf    : IFlow<T> → ISeed<IOptional<T>>
- LastOf     : IFlow<T> → ISeed<IOptional<T>>
- Drained    : IFlow<T> → ISeed<IEnumerable<T>>

Example:

static IEnumerable<Post> DeletableBy(User u, Post p)
{
    if (p.AuthorId == u.Id || u.IsAdmin)
        yield return p;
}

---

## Naming Rules

Always describe RESULT, never action.

Correct:
- NeedingEvaluation
- MatchingEntry
- SanitizedHtml
- WithMentions
- RelevantPosts
- PagedPosts

Incorrect:
- NeedsEvaluation
- IsValid
- StorePost
- HandleX

---

## Naming Patterns

- WithX → enriched object
- ToX / AsX → transformation
- Xing → resulting set
- InX → state after effect

---

## Validation

Attributes define rules.

Validation is executed explicitly:

.Effect(Validated<T>)

---

## Layering

HTTP → UseCase → Domain

Explicit mapping:

.Craft(ToCommand)

---

## Example: Create Post

var post = await new SeedFromJson<CreatePostRequest>(body)
    .Craft(ToCreatePostCommand)
    .Effect(Validated<CreatePostCommand>)
    .Craft(WithAuthor)
    .Craft(AsPost)
    .Effect(new InRepo<Post>(repo))
    .Effect(new InSearchIndex(index))
    .Trigger(PublishedPostCreated)
    .Trigger(NotifiedFollowers)
    .Yield();

---

## Mental Model

Not algorithms.

A pipeline of objects representing facts.

---

## Design Rules

1. No bool
2. No null
3. No hidden logic
4. No control flow
5. Steps are only:
   - Transform
   - Select
   - Expand
   - Effect
   - Trigger
6. Naming = result
7. One interface per class
8. Never name a class after an interface or a namespace
9. Every class is public
10. A class with behaviour implements an interface
11. A class with behaviour has no properties
12. Pure data is a record
13. Nothing changes after it is built
14. Smarts only wrap
15. No casting

---

## One Interface Per Class

A class implements exactly one of the library's interfaces.

Correct:
- Effected : ICraft
- Rechecked : IFact
- CraftedSeed : ISeed

Incorrect:
- Cases : IEffect, ICraft

A class that would carry two roles is two classes.

.NET's own contracts do not count against this rule, because they
are framework functionality rather than a role in this library:

- IDisposable, IAsyncDisposable
- IEquatable, IComparable
- IEnumerable (the non-generic one C# requires alongside IEnumerable<T>)

---

## Names Of Implementations

No class is named after an interface, and never after a namespace.

An implementation is a concrete realisation of an intent, and the name
states that intent.

Correct:
- CraftLink : ICraft        two crafts composed
- Effected : ICraft         an input given to an effect first
- Drained : ISeed           everything a flow spawned
- AsReversible : IReversible  a section made from what it is handed

Incorrect:
- Craft : ICraft
- Reversible : IReversible  names the interface, and its namespace too

A class that is nothing but a packaging of what it is handed is named AsX,
as AsCraft, AsEffect, AsSeed, AsTrigger and AsFlow already are.

---

## Every Class Is Public

There are no internal classes. Every step a chain is built from can be named,
held in a variable and composed by whoever uses the library.

A type that only exists to carry something between two of our own classes is
not a reason for an exception; it is a sign that the thing it carries is a
concept, and concepts are public.

---

## Behaviour And Data

A class with behaviour implements an interface. Look for one that already
exists before writing a new one:

- ISeed, ICraft, IEffect, ITrigger, IFlow, IReversible, IFact

A reversal bound to its value needs no input any more, so it is an ITrigger.
Reaching for an existing interface is what keeps a new step composable with
every step already written. Where none of them fits, or fitting one would
contort the design, write a new interface — and design it for reuse, not for
the one class that needs it today.

A class with behaviour has no properties. It acts; it does not expose what it
holds.

Pure data is a record, in the shortest spelling the language allows:

Correct:
    public sealed record ReversalFailure<T>(T Origin, Exception Cause);

Incorrect:
    public sealed class ReversalFailure<T>(T origin, Exception cause)
    {
        public T Origin { get; } = origin;
        public Exception Cause { get; } = cause;
    }

A record carries data and no behaviour, so the interface rule does not reach
it.

---

## Nothing Changes After It Is Built

An object is built and then stands. No field is written after construction,
nothing is added to a list a second caller can see.

Where a run has to carry state onwards — how far a reversible section got, for
instance — the state travels in the value the chain passes on, not in a
collector the steps share:

Correct:
    record Noted<T>(T Value, ITrigger Reversal)      // the value, and what to take back
    taken = new TriggerLink(justNoted, noted.Reversal)

Incorrect:
    ledger.Note(() => reversal.Fire(value))          // writes into shared state

---

## Smarts

A smart wraps, and does nothing else. It builds the objects a call needs and
hands the result back. It runs no costly logic: no value is read, no effect
fired, no sequence walked while the chain is still being built.

Calling a chaining method is still wrapping. Every Trigger, Effect and Craft
in this library builds a link and returns it, so a smart that calls one has
built an object and nothing more:

Correct:
    public static ICraft<TInput, TCrafted> Trigger<TInput, TCrafted>(
        this ICraft<TInput, TCrafted> origin, Action trigger
    ) => origin.Trigger(new AsTrigger(trigger));

What a smart must not do is reach for what the chain has not asked for yet:

Incorrect:
    public static ISeed<T> AsSeed<T>(this IScalar<T> scalar) =>
        new AsSeed<T>(scalar.Value());

That one reads the value while the chain is being written, not when it is
yielded. The correct one hands the scalar on and lets AsSeed ask for the value
at yield time.

---

## Tests

A test class has no members: no fields, no helper methods, no nested types.
What several tests need is a class of its own, beside the examples.

One assert per test. Where a run has to fail before the assert, record the
failure rather than asserting it, so the assert that matters is the only one:

Correct:
    await Record.ExceptionAsync(() => section.Yield(0));
    Assert.Equal(["reserve", "undo reserve"], order);

Incorrect:
    await Assert.ThrowsAsync<SectionBroke>(() => section.Yield(0));
    Assert.Equal(["reserve", "undo reserve"], order);

As few statements as possible, and no variable that is used only once. Where a
call is ambiguous, name the type argument:

Correct:
    new AsScalar<int>(42).AsSeed<int>()

Incorrect:
    ((IScalar<int>)new AsScalar<int>(42)).AsSeed()
    IScalar<int> scalar = new AsScalar<int>(42);
    scalar.AsSeed()

---

## Summary

A use case is a pipeline of objects where logic is expressed through transformation and cardinality, not control flow.
