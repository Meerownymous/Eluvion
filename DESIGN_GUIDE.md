# Eluvion Use Case Design – Compact LLM Guide

## Core Model

A use case is a **linear chain of objects**.

Seed → Craft → Craft → Effect → Trigger → Yield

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
- does NOT change the value the chain carries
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

Entry into the chain.

---

## Cardinality = Logic

A use case is always a chain of objects, and how many objects there are is the logic.
Where procedural code asks a question and branches on the answer, a chain carries the
answer as a count:

- a condition that holds       → one object
- a condition that does not    → no object
- several matches              → several objects

Expand is where a count comes from. The method below is the body of such a step: it
hands back one Post where the user may delete it and none where they may not, and
the chain then runs once per object it got.

    static IEnumerable<Post> DeletableBy(User u, Post p)
    {
        if (p.AuthorId == u.Id || u.IsAdmin)
            yield return p;
    }

The `if` sits inside the step, where the language is the language (see Design Rules).

Select is the other direction: one object in, nought or one out. `Matching` is that step on a
flow — it narrows the flow to the values a fact holds for, so the facts that validate a value
also select it (see Validation):

    seed.Spread().Matching(new DeletableBy(user))

The same statement reads either way: as the Expand above, where the step itself yields nought
or one Post, and as a fact the flow is narrowed by. Prefer the fact where the statement is one
a chain also validates against, and the Expand where the step builds what it hands on.

The count carries the decision and nothing asks whether anything was found. The fact is asked
per value at yield time, and it travels as a function or as an object of its own.

Cardinality lives in the type, not in a flag:

- ISeed<T>       → exactly one value
- IFlow<T>       → 0..n values, the chain runs once per value
- IOptional<T>   → 0..1 value (Tonga's)

Crossing between them is explicit:

- Spread     : ISeed<IEnumerable<T>> → IFlow<T>
- FirstOf    : IFlow<T> → ISeed<IOptional<T>>
- LastOf     : IFlow<T> → ISeed<IOptional<T>>
- Drained    : IFlow<T> → ISeed<IEnumerable<T>>

An empty flow is a normal outcome: nothing matched, so nothing runs. Where a use
case has to react to that, the reaction is another step in the chain — one that
breaks the run, or yields something else — not a question asked about the flow.

`AtLeast` is that step where the reaction hangs on how many there are. It takes the
bound and both reactions, so no chain can carry only one of them:

    .Drained()
    .AtLeast(1, onMet: new Stored(repo), onShort: new NothingFound(log))

It is an Effect: the values travel on unchanged, and the counting happens at yield.
Breaking the run is one reaction a caller may pick for the short case — the library
does not decide that an empty or short flow is an error.

---

## Control Flow

The shape of a chain is not decided by the language around it. Where a use case
branches, the branch is a step.

Incorrect:
    if (user.Id == post.AuthorId)
        seed.Effect(new Deleted(repo));
    else
        seed.Effect(new Refused(log));

Correct:
    seed.Branch(() => user.Id == post.AuthorId,
        onTrue: new Deleted(repo),
        onFalse: new Refused(log))

Both paths are parameters of the branching step, not calls that may be left off. The
compiler then asks for the other one, so no chain can quietly lack it, and the step
keeps the primitive it stands in for: `EffectBranch` picks a reaction and the value
travels on unchanged, `CraftBranch` picks between two crafts that deliver the same
type, `TriggerBranch` picks between two triggers. Where the two paths deliver types of
their own, the result is a union and `Cases` acts on it.

`.Branch(…)` takes either pair wherever a step chains — on a seed, a craft, a flow, an
effect and a trigger — and what it hands back follows the pair it was given: two crafts
carry the chain on to the crafted type, two effects or two triggers leave the value
where it was.

A branch is strictly two-way. Where there are more cases than two, or where the origin
itself differs, that is `SeedSwitch`, which takes the first case whose condition holds.
Where the cases rest on the value the chain carries, that is `CraftSwitch` — `.Switch(…)`
on a seed or a craft — which asks its cases of the value in their order and takes an
`otherwise` craft as a parameter, so no switch lacks it. A case is a Select, `T → 0..1`: an
`AsCase` or a class wearing `CaseEnvelope`, named after the situation it answers. Where the
cases are refusals ahead of the rest of the chain, the chain says so: `.VerifiedAgainst(refusals…)`
wherever it stands, the steps flat after it, and `.Settled()` to finish — which a seed envelope
does itself where the section is handed to it, and `.Answered(…)` with one answer for each case of
a `OneOf` outcome does on its way. A refusal there is a
craft case, which sees the value and may take its time to ask the memory about it, or a seed case onto `0..1` — `Eluvion.Seed.AsCase` or a class
wearing its `CaseEnvelope` — which asks the wish or the memory it was built with. A step after
the refusals that can fail on its own, such as a commit another run beat, makes its value or its
failure, and `.CraftOrElse(craft, answer)` answers that failure in its case of the outcome.

The condition travels as a condition, not as the answer it had while the chain was
written: a branch asks it at every yield, as `SeedSwitch` asks its cases, so a chain
built from a changing condition follows the change (see Smarts).

`if`, `bool` and `null` are not what a chain is built from. Inside one step's own
computation they are ordinary language: a comparison handed to a branching step is
how that step learns which way to go.

---

## Null At The Boundary

Both projects compile with nullable reference types on and nullable warnings as
errors, so a value that might be null is a `CS` error rather than a hint. Nothing
inside the library checks for null: its own objects are built so that null cannot
occur, and a check would concede that it might.

A third party makes no such promise. `Arrived<T>` is the one class in `src/Eluvion`
that compares against null. It takes a value from outside, hands it on when it is there,
and throws `NullArrivedException` when it is not:

    new Arrived<Post>(() => JsonSerializer.Deserialize<Post>(body)).Value()

JSON deserialisation goes through it, because the serialiser returns null for the
JSON literal `null`. Anything else that takes a value from outside routes through
this class rather than looking for null itself.

`src/Eluvion.Rules` stands at a boundary of its own, the first of two other places in `src`
that compare against null. A rule asks the compiler for the type or the symbol
behind a piece of syntax, and the compiler answers with nothing where there is nothing
to name — a lambda has no type of its own, `nameof` has no method behind it. Nothing
is an answer there rather than a failure: the rule has no violation to report and
stays silent. `Arrived<T>` would throw instead, and throwing is the one thing an
analyzer must not do.

The pictures are the second. `src/Eluvion.Pictures` writes whatever a use case yields, null
included, into a folder an environment variable may leave unnamed; its tool reads syntax as the
rules do, and the JSON of the pictures, where a ring may have no doc and no reversal. Where an
absence can be a count, they read it as one: the parameter list a class declares is none or one,
selected with `OfType` rather than looked for. Where it is an answer, `is null` or `is { }` takes
it, and `??` and `!` stay out there as everywhere. What the tool needs from outside — a resource
it carries, a process it starts, a picture it reads — comes through `Arrived<T>`, and its absence
stops the tool.

One line in the pictures asks an object for its type, and `ELV16` is switched off around it alone.
A step, a use case and an exception reach a picture as an object: a step hands itself on as
`this`, so the class behind it is known only to the object. `ClassName` calls `GetType()` for the
name of that class, writes the name down and decides nothing by it. A step that names itself
through an interface of its own would break `ELV7`, and its text is no name: a step may write
itself as anything.

---

## Watching A Run

A run is seen from the outside. `Watched<T>` wraps a seed and hands a watch a `Passage` for every
deed a step does while the seed yields: a craft took and yielded, an effect acted, a trigger fired,
a flow spawned, a step threw.

    await new Watched<Post>(postCreation, new AsEffect<Passage>(passages.Add)).Yield();

The envelopes note the passages, so every step that wears one is seen, and a chain is written
without any of this. The watch reaches the envelopes through `Watching`, the one ambient state of
the library; [ADR 0003](docs/adr/0003-a-watched-run-reaches-its-steps-unasked.md) says why.
`Watching` holds the second null check of `src/Eluvion`: an unwatched run finds no watch.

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

A name states the result and nothing else. The one addition is the `Exception`
suffix, which every exception type carries (ELV19): `NullArrivedException` states
what happened, and then says what kind of thing it is.

---

## Naming Patterns

- WithX → enriched object
- ToX / AsX → transformation
- Xing → resulting set
- InX → state after effect

---

## Validation

A fact is a statement about a value, asked rather than stored. `IFact<T>` declares the two
things a fact answers: whether it holds for a value, and what to call it in the message
where it does not.

Validation is a step of the library, not something each caller writes again. `Validated<T>`
asks the facts in the order it was handed them and breaks the run at the first one that does
not hold:

    .Effect(new Validated<CreatePostCommand>(
        new AsFact<CreatePostCommand>(cmd => cmd.Title.Length > 0, "title given"),
        titleWithinLimit
    ))

    .Effect(new Validated<int>(number => number > 0, number => number < 100))

A fact travels as a function or as an object of its own, and neither needs a cast at the call
site: there is a constructor for each, because no implicit conversion reaches a bare lambda
or an interface.

The description is optional and comes second. A fact of its own passes its own class name —
`nameof(TitleWithinLimit)`, a compile-time constant rather than reflection, so ELV16 holds —
and a bare function describes itself as `AsFact`.

It is an Effect: where every fact holds, the value travels on unchanged. Where one does not,
the break is a `UnfulfilledFactException` (ELV19) and its message names the fact — its description
where it has one, its class name otherwise.

The same facts serve selection, because both ask the one interface: `Matching` narrows a flow
to the values a fact holds for (see Cardinality = Logic).

No attribute takes part in this. Nothing in the library reads attributes.

---

## Layering

HTTP → UseCase → Domain

Explicit mapping:

.Craft(ToCommand)

---

## Example: Create Post

var post = await new SeedFromJson<CreatePostRequest>(body)
    .Craft(ToCreatePostCommand)
    .Effect(new Validated<CreatePostCommand>(titleGiven, titleWithinLimit))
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

A chain of objects representing facts.

---

## Design Rules

There are four kinds of rule here, and which kind a rule is decides where it
reaches. Reading a composition rule as a language ban is the most common way to
get this library wrong.

### Composing a use case

How a chain comes about. These say nothing about what happens inside one step.

- **ELV1** No bool in a chain's value — a chain carries objects, never a yes or
  no: no ISeed<bool>, no ICraft<T, bool>
- **ELV2** No null travels a chain
- **ELV3** No hidden logic
- **ELV4** No control flow — the chain's shape is not decided by the language
  around it
- **ELV5** Steps are only:
  - Transform
  - Select
  - Expand
  - Effect
  - Trigger

### Building an object

How a class looks. Inside its own methods the language is the language: an `if`, a
`bool`, a loop are ordinary there, and none of these rules reach into them.

- **ELV6** Naming = result
- **ELV7** One interface per class
- **ELV8** Never name a class after an interface or a namespace
- **ELV9** Every class is public
- **ELV10** A class with behaviour implements an interface
- **ELV11** A class with behaviour has no properties
- **ELV12** Pure data is a record
- **ELV13** Nothing changes after it is built
- **ELV14** Smarts only wrap
- **ELV19** An exception type carries the `Exception` suffix

### Elegant objects

These hold everywhere — inside a method as much as in a chain. They are not about
how a run proceeds but about leaving nothing undecided: each of them is a way of
postponing to run time what the design should have settled.

- **ELV15** No casting — no reference cast, no `as`. A conversion is not a cast
  in this sense: `(int)someLong` converts a value, and `(Action<int>)(x => ...)`
  gives a lambda the type an overload needs. Neither decides a type at run time.
- **ELV16** No type inspection — no `is T`, no `GetType`, no switch on a type.
  `is null` and `is false` are not: they ask about a value, not about a type.
- **ELV17** No `??`
- **ELV18** No `!`

### Layout

How code stands on the page. These hold everywhere as well, and they are about
reading: a line holds one step, and a construct that spans lines begins each of its
parts on a line of its own, at a depth fixed by the line it opened on. They are the
layout rules of [Apia](https://github.com/Meerownymous/Apia).

- **ELV24** A line holds one step, whatever its length:
  - A call behind the first of its chain begins a line.
  - Where a call holds a call that takes arguments, each of its arguments begins a line.
  - A body of more than one step begins on the line under its `=>`, and the source of a
    `foreach` under its `in`.
  - A call without arguments, a target-typed `new(…)` and a lambda holding one call count
    as values.
- **ELV20** A closing parenthesis stands level with the line that opened its pair. Where a
  pair spans lines, the `)` begins a line of its own, behind at most the other closing signs
  of the same level, and what lies between stands one level deeper.
- **ELV21** A broken chain keeps one step on its first line, a name with its first call or a
  construction by itself. Every further call has a line of its own, one level under that line.
- **ELV22** A broken conditional keeps its condition on the first line, and `?` and `:` each
  begin a line one level deeper; two levels where the condition is a broken chain.
- **ELV23** A broken expression body ends its signature line with `=>`, or with `=> await`
  where the body awaits, and the expression begins the next line.

```csharp
public async Task<TOut> Yield(TIn ipt) => await
    second.Yield(
        await first.Yield(ipt)
    );
```

```csharp
new WishedTag(wish)
    .VerifiedAgainst(
        new UnknownPost(branch, wish.PostId),
        new UnlabelledTag(wish)
    )
    .Effect(
        new InBranch<Tag>(branch)
    )
    .Craft(
        new CommittedBranch<Tag, NoSuchPost, Unacceptable>(branch)
    )
```

### Enforced By The Build

Some of these rules are an analyzer rather than prose, so breaking one stops the build and
cannot be read past. `src/Eluvion.Rules` holds them, `.editorconfig` raises each id to
`error`, the layout rules ELV21 to ELV24 excepted, which warn, and the diagnostic states the correction and carries its `ELV` id, so the reasoning
behind it is found here.

The same rules are published as **`Eluvion.Rules`**, for the projects that write use cases —
that is where the hurdle is wanted, and an agent routes around prose wherever it reads it.
Installing `Eluvion` carries none of them: opting in is a sentence of its own, and raising an
id to `error` is another. See [ADR 0002](docs/adr/0002-the-rules-ship-as-their-own-package.md).

Enforced here, over `src/Eluvion`, `src/Eluvion.Pictures`, `src/Eluvion.Pictures.Tool`, the
examples, and the tests of each:

- **ELV1** — `bool` as a type argument of one of the library's own interfaces: `ISeed<bool>`,
  `ICraft<T, bool>`, a step whose envelope names `bool` as the value it yields, and a step built
  in place on one. The question is put to the compiler and never to how a name is spelled, so a
  `bool` inside a step's own method and a `Func<bool>` handed to `CraftBranch` are a different
  matter and stay. So does an `IFact<bool>`: a fact is asked about a value rather than carrying
  one, and a chain that does carry a bool is reported at the interface carrying it.
- **ELV4** — an `if`, a `switch` or a `?:` holding a call that yields a chain, as `seed.Craft(...)`
  and `flow.Matching(...)` do. The rule reports too little rather than too much, and both of its
  gaps are deliberate. A branch that picks a step and hands it on passes, because that is how a
  branching step is built: `CraftBranch`, `EffectBranch` and `TriggerBranch` each end in
  `(condition() ? onTrue : onFalse)`, so a rule reading a picked step as a chain would flag the
  very pattern this one asks for. A step or a chain built with `new` inside a branch passes for
  the same reason — constructing a step to hand on and constructing a chain look alike — and
  following the step a branch puts in a variable would need dataflow across statements on top. A
  false alarm on correct code teaches the suppression reflex, which nothing takes away again, so
  what is flagged is the one shape with no defence: the chain assembled inside the branch itself.
  The library builds no chains, so this rule only ever speaks in the code that writes use cases.
- **ELV14** — a smart that runs something while the chain is written: inside an extension
  method on one of the library's interfaces, or one answering with one, a call that yields, acts,
  fires or asks what it is called on — `Yield`, `Act`, `Fire`, `Holds`, and `Value` on a scalar —
  and every `await`. What a lambda, an anonymous method or a local function in the smart does
  runs with the chain and is not touched, and neither is a method that is no smart.
- **ELV15** — a reference cast, an unboxing and an `as`: each writes a type down and leaves the
  run to agree with it. A conversion of the value is not one, so `(int)someLong` stays, and
  neither is a cast of an expression that has no type of its own, so `(Func<int>)(() => 42)`
  stays as well — that cast is what gives a lambda the type an overload asks for.
- **ELV16** — a type test, a pattern that names a type, a case or a switch arm on a type, and a
  `GetType` call. A pattern that asks about a value — `is null`, `is false`, `is { Length: 0 }`
  — is a different question and is not touched, and `nameof` and `typeof` are compile-time
  constants rather than a look at a run's types. An `as` is ELV15's to report, not this one's.
- **ELV17** — `??` and `??=`
- **ELV18** — the null-forgiving `!`. The rule reads wider than that, and the rest of it stays
  prose: an inequality and a logical not are not touched.
- **ELV20** — a `)` closing a pair that spans lines, unless it begins its line, behind at most
  other closing signs, at the indentation of the line holding its `(`. It fails the build.
- **ELV21** — in a chain that breaks at a `.`, a call behind the first that shares its line,
  and a `.` beginning a line at another depth than one level under the line the chain starts on.
- **ELV22** — a `?` or `:` of a conditional spanning lines that does not begin a line one level
  under the line the conditional starts on, two levels where its condition holds a broken chain.
- **ELV23** — an expression body whose `=>` begins a line, whose `await` stands below its `=>`,
  or whose broken chain or conditional begins behind the `=>`.
- **ELV24** — a step that shares its line with another one: a call behind the first of its
  chain, an argument beside one that holds a call with arguments, and a body of more than one
  step beside its `=>` or its `in`. An interpolated string and an attribute are read as one piece.

`.editorconfig` raises ELV20 to `error` and keeps ELV21 to ELV24 at `warning`, the severities
Apia gives the same rules.

That the analyzer ran at all is checked too, because the way it stops working is silent:
a `Microsoft.CodeAnalysis.CSharp` above the compiler in the SDK runs no analysis, reports
nothing and leaves the build green. `tests/Eluvion.Canary` breaks every enforced rule on
purpose and is expected not to compile, so a green build there is the alarm:

    dotnet build tests/Eluvion.Canary/Eluvion.Canary.csproj    # must fail, with ELV1, ELV4, ELV15 to ELV18 and ELV20, and warn ELV21 to ELV24

It is deliberately outside `Eluvion.sln`. CI builds it on its own and fails where it compiles
or where an expected id is missing. A rule the analyzer gains gets a method in `Flagged` and
its id in that step's list.

`src/Eluvion.Rules` itself is the one place in `src` the rules are not checked by the
compiler, because a project cannot analyze itself; there they hold by hand.

---

## Doc Comments

The interfaces carry the rules, because an agent that consumes the package sees them
and nothing else.

Each primitive interface gets:

- **`<summary>`** — what the thing *is*, one or two sentences. Present tense, no activity verbs.
- **`<remarks>`** — how to name an implementation, with two or three real examples; the mistake
  this primitive invites; a link to this guide.

Example:

    /// <summary>
    /// A step that acts on the world outside and lets the value travel on unchanged.
    /// </summary>
    /// <remarks>
    /// Name an implementation after the state it establishes — InRepo, ReservedStock —
    /// never after an activity. If the write produces a new value, it is an ICraft instead.
    /// </remarks>

Implementations inherit their meaning from the interface. Envelopes, links and morphs that
only delegate stay undocumented; CS1591 is suppressed for them in the csproj.

---

## One Interface Per Class

A class implements exactly one of the library's interfaces.

Correct:
- Effected : ICraft
- Spread : IFlow
- CraftedSeed : ISeed

Incorrect:
- StoredAndNotified : IEffect, ICraft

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
    ledger.Note(() => reversal.Act(value))          // writes into shared state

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

One smart is excepted, and `ELV14` is switched off around it alone: `.Yield(…)`
with one answer for each case of a `OneOf` outcome. It is `.Answered(…).Yield()`
said at once, for the edge that turns an outcome into its reply — a route, a
consumer — where the chain is written and run in one statement anyway. The answer
itself is a step, `Answered`, so a chain that is handed on rather than run says
`.Answered(…)` and leaves the yield to whoever holds it.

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

A use case is a chain of objects where logic is expressed through transformation and cardinality, not control flow.
