# Which DESIGN_GUIDE rules a Roslyn analyzer can fail the build on

Research note. Question: of the rules in [DESIGN_GUIDE.md](../../DESIGN_GUIDE.md), which can be
enforced by a `DiagnosticAnalyzer` such that the **build fails** — a compiler error, not a squiggle —
when the rule is broken?

Every factual claim below is tied to the source that owns it: Microsoft Learn, the
`dotnet/roslyn`, `dotnet/sdk` and `dotnet/roslyn-analyzers` repositories, or a measurement taken in
this worktree. Measurements are marked **[probe]** and the environment is stated in
[Probe environment](#probe-environment).

The note describes the code as it was when we wrote it. A link to a file that has changed its name or
its content since, or is gone, leads to the commit of this note.

---

## 1. The mechanics of "the build fails"

### 1.1 Severity: how a diagnostic becomes an error

An analyzer reports a `Diagnostic` created from a `DiagnosticDescriptor`. Two different things are
called severity:

- `DiagnosticDescriptor.DefaultSeverity` — what the analyzer author declares. It is only a default.
- `Diagnostic.Severity` — the effective severity after filtering.

The mapping from the declared default to a report action is
[`DiagnosticDescriptor.MapSeverityToReport`](https://github.com/dotnet/roslyn/blob/0cafd59c80ae01a855028d5902e0964710b5b829/src/Compilers/Core/Portable/Diagnostic/DiagnosticDescriptor.cs)
(`Error → ReportDiagnostic.Error`, `Warning → Warn`, `Info → Info`, `Hidden → Hidden`).

The `.editorconfig` route is the one Microsoft documents for consumers. From
[Configure code analysis rules](https://learn.microsoft.com/en-us/dotnet/fundamentals/code-analysis/configuration-options),
the build-time behaviour table:

| Severity configuration value | Build-time behavior |
| --- | --- |
| `error` | "Violations appear as build *errors* and cause builds to fail." |
| `warning` | "Violations appear as build *warnings* but do not cause builds to fail (unless you have an option set to treat warnings as errors)." |
| `suggestion` | build messages |
| `silent` / `none` | not visible / rule suppressed completely |
| `default` | the rule's declared default |

Syntax, same page:

```ini
dotnet_diagnostic.<rule ID>.severity = <severity value>
dotnet_analyzer_diagnostic.category-<rule category>.severity = <severity value>
dotnet_analyzer_diagnostic.severity = <severity value>
```

Documented precedence on that page: individual rule ID beats category, category beats all-rules. The
bulk forms (`dotnet_analyzer_diagnostic…`) "only affect rules that are enabled by default", and are
ignored entirely if `AnalysisMode`/`AnalysisLevel` is used to bulk-enable rules.

**[probe]** Measured on an analyzer written for this note:

| Declared descriptor | Consumer configuration | Result |
| --- | --- | --- |
| `DefaultSeverity: Error`, enabled | none | `error ELU0001`, `dotnet build` exit 1 |
| `DefaultSeverity: Warning`, enabled | none | `warning ELU0003`, build succeeds |
| `DefaultSeverity: Warning`, enabled | `dotnet_diagnostic.ELU0003.severity = error` | `error ELU0003`, exit 1 |
| `DefaultSeverity: Warning`, enabled | `-p:TreatWarningsAsErrors=true` | `error ELU0003`, exit 1 |
| `DefaultSeverity: Warning`, enabled | `-p:WarningsAsErrors=ELU0003` | `error ELU0003`, exit 1 |
| `DefaultSeverity: Warning`, **`isEnabledByDefault: false`** | none | nothing reported |
| same | `dotnet_diagnostic.ELU0004.severity = error` | `error ELU0004`, exit 1 |
| same | `dotnet_analyzer_diagnostic.severity = error` | nothing reported (bulk does not enable a disabled rule) |

So there are two independent ways to reach a failing build, and both work:

1. declare `DiagnosticSeverity.Error` in the descriptor — the rule fails the build out of the box;
2. declare `Warning` (or ship the rule disabled) and let the consuming project raise it to `error`
   in `.editorconfig`.

The second is the recommended shape for a library's opinionated rules: `isEnabledByDefault: false`
plus a documented `.editorconfig` snippet means nobody's build breaks on upgrade, and a team that
wants the rule gets a hard error from one line.

### 1.2 `TreatWarningsAsErrors`, `WarningsAsErrors`, `NoWarn`

From [Compiler Options — errors and warnings](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/compiler-options/errors-warnings):

- `TreatWarningsAsErrors` — "All warning messages are instead reported as errors. The build process
  halts (no output files are built)." The page warns of a difference from the `-warnaserror` MSBuild
  switch: "`TreatWarningsAsErrors` only impacts the C# compiler, not any other MSBuild tasks"; and
  with the property set "the compiler doesn't produce any output on any warnings", while the switch
  does.
- `WarningsAsErrors` / `WarningsNotAsErrors` override it for a list of IDs. The page says "This
  option can be used with all *CS* warnings" and does not mention analyzer IDs — but **[probe]**
  `-p:WarningsAsErrors=ELU0003` promoted an analyzer warning to an error. That is consistent with
  the compiler source: the filter looks the ID up in `specificDiagnosticOptions` by string, with no
  CS-only check (see §1.3).
- `NoWarn` — suppresses by ID; "You need to specify only the numeric part" for CS IDs; `nullable`
  disables all nullability warnings.
- `CodeAnalysisTreatWarningsAsErrors` ([MSBuild properties for .NET SDK projects](https://learn.microsoft.com/en-us/dotnet/core/project-sdk/msbuild-props)) —
  "If you use the `-warnaserror` flag when you build your projects, .NET code quality analysis
  warnings are also treated as errors… set [it] to `false`" to opt out. It is documented for the
  SDK's own CA rules.
- `EnforceCodeStyleInBuild` (same page) — ".NET code style analysis is disabled, by default, on
  build for all .NET projects… All code style rules that are configured to be warnings or errors
  will execute on build and report violations." This is needed only for the `IDExxxx` family;
  third-party analyzers with their own IDs do not depend on it.

### 1.3 What a consumer can turn off — precisely

The authority is
[`CSharpDiagnosticFilter`](https://github.com/dotnet/roslyn/blob/0cafd59c80ae01a855028d5902e0964710b5b829/src/Compilers/CSharp/Portable/Compilation/CSharpDiagnosticFilter.cs).
Analyzer diagnostics go through it: `AnalyzerDriver.GetFilteredDiagnostic` calls
`compilation.Options.FilterDiagnostic(diagnostic, …)`
([AnalyzerDriver.cs](https://github.com/dotnet/roslyn/blob/0cafd59c80ae01a855028d5902e0964710b5b829/src/Compilers/Core/Portable/DiagnosticAnalyzer/AnalyzerDriver.cs), `GetDiagnosticSink`/`GetFilteredDiagnostic`),
and `CSharpCompilationOptions` routes that to `CSharpDiagnosticFilter.Filter`. The documented
precedence, quoted from `GetDiagnosticReport`:

```
///     1. Warning level
///     2. Command line options (/nowarn, /warnaserror)
///     3. Custom severity configuration applied by analyzer
///     4. Editor config options (syntax tree level)
///     5. Global analyzer config options (compilation level)
///     6. Global warning level
///
/// Pragmas are considered separately.
```

Two things follow, and they matter:

**An analyzer's `Error` is not a compiler error.** Step 2 is a plain
`specificDiagnosticOptions.TryGetValue(id, out report)` — no severity guard — and
`if (report == ReportDiagnostic.Suppress) return ReportDiagnostic.Suppress;`. Pragma handling is
`tree?.GetPragmaDirectiveWarningState(id, position)`, again by ID, with no severity guard. So
`<NoWarn>`, `.editorconfig severity = none` and `#pragma warning disable` all work on a diagnostic
whose `DefaultSeverity` is `Error`. A real `CSxxxx` compiler error is immune to both.

**[probe]** confirms the asymmetry:

| Escape | analyzer `ELU0001` (Error, configurable) | compiler `CS0029` (error) |
| --- | --- | --- |
| `#pragma warning disable <id>` | suppressed | still an error |
| `<NoWarn><id></NoWarn>` | suppressed | still an error |
| `.editorconfig severity = none` | suppressed | n/a |
| `[SuppressMessage("…","<id>")]` | suppressed | not applicable — `SuppressMessageAttributeState.IsDiagnosticSuppressed` returns false for diagnostics tagged `WellKnownDiagnosticTags.Compiler` |

Honest summary: **an analyzer can make a build fail, but it cannot make a build fail that the
consumer insists on keeping green.** The analyzer owns the default; the consumer owns the override.

### 1.4 `NotConfigurable`, and the one hole in it

`WellKnownDiagnosticTags.NotConfigurable` is documented in
[WellKnownDiagnosticTags.cs](https://github.com/dotnet/roslyn/blob/0cafd59c80ae01a855028d5902e0964710b5b829/src/Compilers/Core/Portable/Diagnostic/WellKnownDiagnosticTags.cs)
as: "Indicates that the diagnostic is not configurable, i.e. it cannot be suppressed or filtered or
have its severity changed." `CSharpDiagnosticFilter.Filter` short-circuits on it before any option
or pragma is consulted:

```csharp
else if (d.IsNotConfigurable())
{
    if (d.IsEnabledByDefault)
    {
        // Enabled NotConfigurable should always be reported as it is.
        return d;
    }
    …
}
```

**[probe]** with a descriptor `DefaultSeverity: Error` + `NotConfigurable`:

| Escape | result |
| --- | --- |
| `#pragma warning disable ELU0002` | **still an error** |
| `<NoWarn>ELU0002</NoWarn>` | **still an error** |
| `dotnet_diagnostic.ELU0002.severity = none` | **still an error** |
| `dotnet_diagnostic.ELU0002.severity = suggestion` | **still an error** |
| `dotnet_analyzer_diagnostic.category-Eluvion.severity = none` | **still an error** |
| `[SuppressMessage("Eluvion","ELU0002")]` on the type | **suppressed** |
| `[SuppressMessage("Eluvion","ELU0002")]` on the method | **suppressed** |

The last two rows contradict the doc comment, and the Roslyn source explains why:
[`SuppressMessageAttributeState.IsDiagnosticSuppressed`](https://github.com/dotnet/roslyn/blob/0cafd59c80ae01a855028d5902e0964710b5b829/src/Compilers/Core/Portable/DiagnosticAnalyzer/SuppressMessageAttributeState.cs)
bails out only for `WellKnownDiagnosticTags.Compiler` ("SuppressMessage attributes do not apply to
compiler diagnostics") and never checks `IsNotConfigurable`. The attribute suppression runs as a
separate pass (`AnalyzerDriver.FilterDiagnosticsSuppressedInSource`), not through the filter.

So `NotConfigurable` closes four doors and leaves one open. **Do not use it.** A diagnostic that
cannot be dialled down is hostile to consumers, it is not actually unsuppressable, and the tag also
changes how Roslyn schedules the analyzer (`AnalyzerDriver.ComputeNonConfigurableAndCustomConfigurableAnalyzers`
forces such analyzers to always run).

One tag *is* worth knowing: declaring `DefaultSeverity = Error` blocks third-party
`DiagnosticSuppressor`s. `AnalyzerDriver.ApplyProgrammaticSuppressionsCore` filters the candidate set
with a comment that spells out the policy:

```csharp
// We do not allow analyzer based suppressions for following category of diagnostics:
//  1. Diagnostics which are already suppressed in source via pragma/suppress message attribute.
//  2. Diagnostics explicitly tagged as not configurable by analyzer authors …
//  3. Diagnostics which are marked as error by default by diagnostic authors.
var suppressableDiagnostics = reportedDiagnostics.Where(d => !d.IsSuppressed &&
                                                             !d.IsNotConfigurable() &&
                                                             d.DefaultSeverity != DiagnosticSeverity.Error &&
                                                             …);
```

### 1.5 Does the rule reach library users?

Shipping the analyzer inside the package is the only way the rules reach someone who installs
Eluvion from NuGet.

The layout is fixed by
[.NET Compiler Platform Analyzer Formats for NuGet](https://learn.microsoft.com/en-us/nuget/guides/analyzers-conventions):

```
$/analyzers/{framework_name}{version}/{supported_architecture}/{supported_language}/{analyzer_name}.dll
```

`dotnet` is "presently the only valid value" for the framework name; `supported_language` is `cs`,
`vb` or `fs`, and "if no language is specified then the DLL is assumed to apply to *all* languages
that support analyzers". So a C# analyzer goes to `analyzers/dotnet/cs/`. The
`roslyn<version>` convention for multi-targeting the compiler is documented in the SDK's resolver
([ResolvePackageAssets.cs, `AnalyzerResolver`](https://github.com/dotnet/sdk/blob/v9.0.100/src/Tasks/Microsoft.NET.Build.Tasks/ResolvePackageAssets.cs)):
"a package may include `analyzers/dotnet/roslyn3.7/analyzer.dll` … only the assets in the folder
with the highest applicable compiler version are picked."

Packing properties, from [NuGet pack and restore as MSBuild targets](https://learn.microsoft.com/en-us/nuget/reference/msbuild-targets):

- `IncludeBuildOutput` — "whether the build output assemblies should be packed into the *.nupkg*
  file or not". A *standalone* analyzer package sets it to `false`, because the analyzer DLL belongs
  in `analyzers/dotnet/cs`, not in `lib/`.
- `DevelopmentDependency` — "specifies whether the package is marked as a development-only
  dependency, which prevents the package from being included as a dependency in other packages.
  With `PackageReference` (NuGet 4.8+), this flag also means that compile-time assets are excluded
  from compilation."
- Arbitrary files go in with `<None Include="…" Pack="true" PackagePath="analyzers/dotnet/cs" />`.

**[probe]** Two shapes were built and consumed from a local feed:

1. **One package.** `Elu.Lib` with `lib/net9.0/Lib.dll` *and* `analyzers/dotnet/cs/An.dll`. A
   consumer with a plain `<PackageReference Include="Elu.Lib" />` got the analyzer and a failing
   build. This is the shape that reaches library users with no action on their part.
2. **Separate analyzer package** (`IncludeBuildOutput=false`, `DevelopmentDependency=true`,
   `PackagePath="analyzers/dotnet/cs"`) — packs correctly; a consumer has to reference it
   explicitly, and because of `DevelopmentDependency` it does not flow transitively to *their*
   consumers.

A finding worth flagging, because it is the opposite of what the metadata suggests: **on the .NET 9
SDK, `ExcludeAssets="analyzers"` on the `PackageReference` does not disable a packaged analyzer.**

**[probe]** With `ExcludeAssets="analyzers"`, `ExcludeAssets="all"` and
`IncludeAssets="compile;runtime"`, `project.assets.json` correctly omitted the analyzers group — and
`csc` was still handed `/analyzer:…/elu.lib/1.0.0/analyzers/dotnet/cs/An.dll`, and the build still
failed. (Verified with `-nr:false` and after deleting `obj`/`bin`, so it is not stale MSBuild state.)

The cause is in the SDK. In
[ResolvePackageAssets.cs at v9.0.100](https://github.com/dotnet/sdk/blob/v9.0.100/src/Tasks/Microsoft.NET.Build.Tasks/ResolvePackageAssets.cs),
`WriteAnalyzers()` enumerates the raw package file list, not the resolved asset groups:

```csharp
private void WriteAnalyzers()
{
    AnalyzerResolver resolver = new(this);
    foreach (var library in _lockFile.Libraries)      // every library in the lock file
    {
        if (!library.IsPackage()) continue;
        foreach (var file in library.Files)           // every file in the package
            resolver.AddFile(file, library);
        resolver.CompleteLibraryAnalyzers();
    }
}
```

On [`dotnet/sdk` main](https://github.com/dotnet/sdk/blob/52d793a9acaa36814dc55f9c071d3da4f1abe23c/src/Tasks/Microsoft.NET.Build.Tasks/ResolvePackageAssets.cs)
this has been split behind an opt-in: `WriteAnalyzers()` now checks
`_lockFile.PackageSpec?.RestoreMetadata?.RestoreEnableAnalyzerAssets == true` and, when set, calls
`WriteAnalyzerAssets()`, which reads `library.AnalyzerAssets` from the compile-time target — i.e. the
exclusion-aware list. Until a consumer is on an SDK with that switch enabled, the only ways out of a
packaged analyzer are the per-rule escapes in §1.3 and dropping the package.

Practical consequence for Eluvion: **put the analyzer in the Eluvion package, give every rule
`isEnabledByDefault: false`, and ship the `.editorconfig` block in the README.** Shipping
enabled-by-default errors in the library package would mean a consumer who takes an Eluvion upgrade
gets a broken build they cannot cleanly opt out of asset-wise.

### 1.6 What this repo has switched on today

- [`src/Eluvion/Eluvion.csproj`](../../src/Eluvion/Eluvion.csproj): `net9.0`,
  `ImplicitUsings enable`, **`<Nullable>disable</Nullable>`**, `RootNamespace Eluvion`,
  `PackageReference` to `OneOf 3.0.271` and `Tonga 0.19.0`. Nothing else — no analyzer properties,
  no `TreatWarningsAsErrors`.
- [`tests/Eluvion.Tests/Eluvion.Tests.csproj`](../../tests/Eluvion.Tests/Eluvion.Tests.csproj):
  `net9.0`, `<Nullable>enable</Nullable>`, xunit 2.9.2, `IsPackable false`.
- No `.editorconfig` anywhere in the repository, and no `Directory.Build.props`/`.targets`.
- [`.github/workflows/ci-cd.yml`](../../.github/workflows/ci-cd.yml) builds and tests in `Release`
  and packs on a tag; it passes no `-warnaserror`.
- Packaging regression worth noting while here: commit `02e769b` ("Ship the docs with the package")
  added `GenerateDocumentationFile`, `PackageId`, `PackageReadmeFile` and the rest to
  `Eluvion.csproj`, and the merge `0212cdf` resolved that file in favour of `origin/main` and
  dropped the whole block. At `HEAD` (`0a53972`) the project has **no** pack metadata. Any analyzer
  packaging work has to restore that first.

So the starting position is: analysis is at the SDK default (`EnableNETAnalyzers` defaults to true
for .NET 5+ per the MSBuild properties page, with only the default-on CA rules), nullable is off in
`src`, and nothing is promoted to an error.

---

## 2. Rule-by-rule classification

Legend — **Full**: a deterministic syntactic/semantic check, no judgement.
**Partial**: a useful approximation; the false positives and negatives are named.
**None**: needs human judgement.

Counts: **17 Full, 21 Partial, 15 None** across 53 rules.

### 2.1 The fifteen numbered Design Rules

| # | Rule | Class | Note |
| --- | --- | --- | --- |
| 1 | No bool | **Partial** | A ban on `bool`/`System.Boolean` in the signatures of types implementing a primitive is deterministic. False positives today: `Rechecked : IFact` returns `bool` twice and the five `SeedSwitch` constructors take `Func<bool>` ([src/Eluvion/Fact/Rechecked.cs](https://github.com/Meerownymous/Eluvion/blob/561277a1492bbc2bea28d155d6680a551fef1479/src/Eluvion/Fact/Rechecked.cs), [src/Eluvion/Seed/SeedSwitch.cs](../../src/Eluvion/Seed/SeedSwitch.cs)); also `IEquatable<T>.Equals`, `operator ==`, `TryX` patterns. False negative: a `bool` smuggled inside a record field or a tuple element. |
| 2 | No null | **Partial** | The literal ban (`null`, `default` for a reference type, `?.`, `??`, `!`) is deterministic. "No null" in the sense of *no null ever reaching a step* is what nullable reference types give, and only as far as the annotations of third-party APIs are honest. See §4.1 — most of this needs no custom analyzer. |
| 3 | No hidden logic | **None** | "Hidden" is the judgement. Nothing distinguishes a legitimate private helper from logic that should have been a named step. |
| 4 | No control flow | **Full** | A ban on a fixed set of `SyntaxKind`s. One scope conflict: the guide's own cardinality example (`static IEnumerable<Post> DeletableBy(…) { if (…) yield return p; }`) uses `if`, so a literal ban flags the sanctioned pattern. Scope the rule to types implementing a primitive and exempt iterator methods, or decide the rule means "no control flow in a step's own body". `src/` contains no `if`/`switch` today. |
| 5 | Steps are only Transform / Select / Expand / Effect / Trigger | **Partial** | Most of this the compiler already does: `IEffect<TIn>.Act(TIn) : Task` cannot return a changed value, `ITrigger.Fire()` cannot see one. What is left — "is this `ICraft` really a transformation and not a disguised effect?" — is judgement. An analyzer can approximate it: flag an `ICraft` implementation whose body awaits a member of a type that is not one of its constructor parameters. |
| 6 | Naming = result | **Partial** | See §3.6. Deterministic sub-checks (imperative verb prefix, `Is`/`Has`/`Needs`/`Should`/`Can` prefix) catch `StorePost`, `IsValid`, `NeedsEvaluation`, `HandleX`. They need a word list, so both error directions exist: `Cases` and `Kinds` are plural nouns a naive "third-person -s" check would flag; `Evaluate` spelled `Evaluation` passes. |
| 7 | One interface per class | **Full** | See §3.1. |
| 8 | Never name a class after an interface or a namespace | **Full** | See §3.2. The namespace half is **CA1724**, already shipped (§4.2). |
| 9 | Every class is public | **Full** | See §3.3. |
| 10 | A class with behaviour implements an interface | **Partial** | "Has behaviour" must be approximated as "declares an instance method that is not an `object` override". False positives: a `static` smarts class, a record with a computed member, an explicit interface implementation. |
| 11 | A class with behaviour has no properties | **Full** | See §3.4. |
| 12 | Pure data is a record | **Partial** | "A class whose only members are get-only properties and `object` overrides should be a record" is checkable. False negative: a data class that also carries one trivial method. False positive: a class that must be a class for a framework reason (serialiser, EF entity) — not Eluvion's concern but very much a consumer's. |
| 13 | Nothing changes after it is built | **Partial** | Split: "no field is written after construction" is **Full** (§3.5); "nothing is added to a list a second caller can see" needs escape analysis and is not decidable in general. |
| 14 | Smarts only wrap | **Partial** | See §3.7. The "builds an object and returns it" shape is checkable; "runs no costly logic" is approximated by a denylist of calls (`Yield`, `Act`, `Fire`, `Value`, `await`, enumeration). |
| 15 | No casting | **Full** | See §3.8. There are five live violations in `SeedSwitch.cs` (`(IFact)` × 5 and `as ISeed<TSeed>` × 3). |

### 2.2 The prose sections

| Rule (section) | Class | Note |
| --- | --- | --- |
| A class implements exactly one of the library's interfaces (*One Interface Per Class*) | **Full** | §3.1. The exemption list is given explicitly in the guide — `IDisposable`, `IAsyncDisposable`, `IEquatable`, `IComparable`, `IEnumerable` — so the allowlist is data, not judgement. |
| A class that would carry two roles is two classes (*One Interface Per Class*) | **None** | Prescribes the fix, not a condition; the condition is the row above. |
| No class is named after an interface (*Names Of Implementations*) | **Full** | §3.2. |
| No class is named after a namespace (*Names Of Implementations*) | **Full** | CA1724, §4.2. |
| A class that is nothing but packaging is named `AsX` (*Names Of Implementations*) | **None** | "Nothing but a packaging of what it is handed" is the judgement. |
| There are no internal classes (*Every Class Is Public*) | **Full** | §3.3. |
| A carrier type between two of our own classes is no exception (*Every Class Is Public*) | **None** | Restates the motive. |
| Look for an interface that already exists before writing a new one (*Behaviour And Data*) | **None** | |
| Where none fits, design the new interface for reuse (*Behaviour And Data*) | **None** | |
| A reversal bound to its value is an `ITrigger` (*Behaviour And Data*) | **None** | Requires knowing a type's intent. |
| Pure data is a record, in the shortest spelling the language allows (*Behaviour And Data*) | **Partial** | "Shortest spelling" is checkable as "a record that declares get-only properties with a matching constructor instead of positional parameters" — the guide's own Incorrect example. False negatives for records whose shortest form is genuinely longer (inheritance, `init` with validation). |
| A record carries data and no behaviour (*Behaviour And Data*) | **Partial** | Flag a `record` declaring a method other than an `object` override or a deconstructor. False positive: `ToString()` customisation via a method; operators. |
| No field is written after construction (*Nothing Changes After It Is Built*) | **Full** | §3.5. |
| Nothing is added to a list a second caller can see (*Nothing Changes*) | **Partial** | Flag a mutating call (`Add`/`Remove`/`Clear`/indexer set) on a field or on a constructor parameter. False negative: mutation through a method that was handed the collection. False positive: a local collection built then handed on once. |
| Run state travels in the value, not in a shared collector (*Nothing Changes*) | **None** | Distinguishing "the value the chain passes on" from "a collector the steps share" is design judgement. |
| A smart builds the objects a call needs and hands the result back (*Smarts*) | **Partial** | §3.7. |
| A smart reads no value, fires no effect, walks no sequence while the chain is built (*Smarts*) | **Partial** | §3.7 — a call denylist. Catches the guide's own Incorrect example (`scalar.Value()` inside `AsSeed`). Misses an indirection one level deep. |
| A test class has no members: no fields, no helper methods, no nested types (*Tests*) | **Full** | §3.9. |
| One assert per test (*Tests*) | **Partial** | §3.9. Reliable because helpers are already banned; misses asserts inside a lambda or a local function. |
| Record the failure rather than asserting it (*Tests*) | **Partial** | Checkable as "a test that invokes `Assert.Throws*` *and* another `Assert.*`" — exactly the guide's Incorrect example. Does not know whether the throw is the assert that matters. |
| As few statements as possible (*Tests*) | **None** | |
| No variable that is used only once (*Tests*) | **Full** | §3.10. |
| Where a call is ambiguous, name the type argument (*Tests*) | **None** | Genuine ambiguity is already a compiler error; "ambiguous to a reader" is judgement. The guide's Incorrect examples (a cast, a one-use local) are caught by rules 15 and *no variable used only once* instead. |

### 2.3 Step semantics, cardinality and naming

| Rule | Class | Note |
| --- | --- | --- |
| Craft, Transform: `T → T'` | **Full — already, by the compiler** | `ICraft<in TIn, TOut>.Yield(TIn) : Task<TOut>` ([src/Eluvion/ICraft.cs](../../src/Eluvion/ICraft.cs)). No analyzer needed. |
| Craft, Select: `T → 0..1 T` | **Partial** | The shape is `ICraft<T, IOptional<T>>`; an analyzer can require that a selecting craft's `TOut` is `IOptional<>` rather than a nullable `T`, but it cannot know that a craft *is* a selection. |
| Craft, Expand: `T → 0..n T'` | **Partial** | As above with `IEnumerable<>`/`IFlow<>`. |
| A Craft is a pure transformation | **None** | Purity of arbitrary code. |
| Effect: `T → T`, does not change the flow value | **Full — already, by the compiler** | `IEffect<TIn>.Act(TIn) : Task` ([src/Eluvion/IEffect.cs](../../src/Eluvion/IEffect.cs)) has no way to return a value. |
| Effect must describe the resulting state | **None** | A naming judgement (`InRepo`, `InSearchIndex`). |
| Trigger: `T → T`, no data change | **Full — already, by the compiler** | `ITrigger.Fire() : Task` ([src/Eluvion/ITrigger.cs](../../src/Eluvion/ITrigger.cs)) never sees the value. |
| Seed: `() → T` | **Full — already, by the compiler** | `ISeed<TSpawned>.Yield() : Task<TSpawned>` ([src/Eluvion/ISeed.cs](../../src/Eluvion/ISeed.cs)). |
| Cardinality lives in the type, not in a flag | **Partial** | Equivalent to rule 1 (no `bool`) plus "no `int count` parameter steering a step". The second half needs judgement. |
| Crossing between `ISeed`/`IFlow`/`IOptional` is explicit | **Partial** | An analyzer can flag the manual crossings — `await foreach` over `IFlow<T>.Yield()`, or `.ToList()` on it — outside the library's own `Spread`/`Drained`/`FirstOf`/`LastOf`. It cannot tell a legitimate consumer loop from a missing `Drained`. |
| Naming: always describe the result, never the action | **Partial** | Same as rule 6. |
| Naming patterns: `WithX`, `ToX`/`AsX`, `Xing`, `InX` | **None** | Which pattern a given step falls under is the judgement. The shape (does the name match one of the four?) is checkable but the rule does not say the name must match one. |
| Validation is executed explicitly via `.Effect(Validated<T>)` | **None** | Requires knowing a chain needs validation. |
| Layering: HTTP → UseCase → Domain | **Partial** | A namespace-dependency direction check is deterministic *if* the layers are namespaces. Eluvion itself has no layer namespaces, so there is nothing to check in this repo today; it would be a rule for consumers, and it needs their namespace map as configuration (`.editorconfig` key-value options are the mechanism — "Third-party analyzer rules can define their own configuration options, with custom key names and value formats", per the configuration-options page). |
| Each layer crossing is a named `Craft` (`.Craft(ToCommand)`) | **None** | |

---

## 3. The enforceable rules in detail

All `SyntaxKind`, `SymbolKind`, `OperationKind` and `WellKnownDiagnosticTags` members named below were
**compile-verified** against `Microsoft.CodeAnalysis` / `Microsoft.CodeAnalysis.CSharp` 4.12.0 (the
Roslyn shipped in SDK 9.0.101) — a file referencing every one of them builds clean. **[probe]**

API reference for the registration surface:
[`AnalysisContext`](https://learn.microsoft.com/en-us/dotnet/api/microsoft.codeanalysis.diagnostics.analysiscontext).
Worth quoting from it, because it constrains the designs below:

- `RegisterCompilationStartAction` — "A compilation start action can register other actions and/or
  collect state information to be used in diagnostic analysis, but **cannot itself report any
  Diagnostics**."
- `RegisterCompilationAction` — "Register an action to be executed for a complete compilation."
- `RegisterSymbolStartAction(Action<SymbolStartAnalysisContext>, SymbolKind)` — start of analysis of a
  symbol *and its members*; the right hook when a rule needs to see a whole type at once.
- `EnableConcurrentExecution` — "such an analyzer must ensure that its actions can execute correctly
  in parallel."
- `ConfigureGeneratedCodeAnalysis` — "It is recommended for the analyzer to invoke this API with the
  required `GeneratedCodeAnalysisFlags` setting." For these rules, `GeneratedCodeAnalysisFlags.None`
  is right: nobody should be told to rename a generated type.

### 3.1 One interface per class (rules 7, *One Interface Per Class*)

`SymbolAnalysisContext` + `SymbolKind.NamedType`. For the type symbol: take `AllInterfaces`, map each
to its `OriginalDefinition`, subtract the allowlist, distinct by original definition, and report if
the count is greater than one.

Pitfalls, all of them live in this repository:

- **`Interfaces` vs `AllInterfaces`.** `Cases<T0,T1> : EffectEnvelope<OneOf<T0,T1>>`
  ([src/Eluvion/Effect/Cases.cs](../../src/Eluvion/Effect/Cases.cs)) declares no interface at all;
  `IEffect<>` arrives through the base class. Only `AllInterfaces` sees it.
- **Generic instantiations.** `ICraft<A,B>` and `ICraft<B,C>` are two distinct `INamedTypeSymbol`s
  for one role. Compare `OriginalDefinition`, or the rule reports `CraftLink`-shaped types falsely.
- **Interfaces from Tonga.** `TextMorph : TextEnvelope`
  ([src/Eluvion/Misc/TextMorph.cs](../../src/Eluvion/Misc/TextMorph.cs)) and
  `DeserializedJson<T> : ScalarEnvelope<T>` ([src/Eluvion/Misc/DeserializedJson.cs](https://github.com/Meerownymous/Eluvion/blob/561277a1492bbc2bea28d155d6680a551fef1479/src/Eluvion/Misc/DeserializedJson.cs))
  pick up `IText` and `IScalar<T>` from the Tonga package, and `Rechecked : IFact`
  ([src/Eluvion/Fact/Rechecked.cs](https://github.com/Meerownymous/Eluvion/blob/561277a1492bbc2bea28d155d6680a551fef1479/src/Eluvion/Fact/Rechecked.cs)) implements a Tonga interface
  even though the guide lists `IFact` among "the library's interfaces". The allowlist must therefore
  be *two* lists — the counted set (Eluvion's `ISeed`, `ICraft`, `IEffect`, `ITrigger`, `IFlow`,
  `IReversible`, plus Tonga's `IFact`) and the ignored set.
- **.NET contracts.** The guide's exemptions, plus `IObserver<T>`, which the guide's list does not
  mention. At the commit of this note, `Observed<T>` is an `IObserver<T>`
  ([src/Eluvion/Flow/Observed.cs](https://github.com/Meerownymous/Eluvion/blob/561277a1492bbc2bea28d155d6680a551fef1479/src/Eluvion/Flow/Observed.cs)). Resolve interface identity by full metadata
  name (`System.IDisposable`), never by simple name.
- **`IEnumerable` + `IEnumerable<T>`** must count as one, as the guide says.
- Resolve the counted interfaces once per compilation with
  `RegisterCompilationStartAction` + `Compilation.GetTypeByMetadataName`, and bail out if Eluvion is
  not referenced — otherwise the analyzer burns time on every project that happens to install it.
- Partial classes: a symbol action fires once for the merged symbol, so no deduplication is needed;
  pick a deterministic location (`symbol.Locations[0]` is not deterministic across partial
  declarations — order the locations).

### 3.2 Never name a class after its interface (rule 8, *Names Of Implementations*)

`SymbolKind.NamedType`. For each counted interface in `AllInterfaces`, strip a leading `I` followed
by an upper-case letter from the interface's `Name` and compare ordinally with the class `Name`.
`Reversible : IReversible` reports; `AsReversible : IReversible` does not, because the rule is
equality and not containment, and the guide names `AsReversible` as correct.

Pitfalls: generic arity suffixes are not in `ISymbol.Name` (good); an interface named without the `I`
convention; a class named after an interface it inherits transitively rather than the one it
implements (use `AllInterfaces`, which is what the guide means — `Reversible : ReversibleEnvelope`
should still report).

The *namespace* half needs no custom analyzer — see §4.2.

### 3.3 Every class is public (rule 9, *Every Class Is Public*)

`SymbolKind.NamedType`, report when `symbol.DeclaredAccessibility != Accessibility.Public` (and,
for a nested type, when any containing type is not public either — `Accessibility` is the *declared*
one, not the effective one).

Pitfalls: skip `symbol.IsImplicitlyDeclared`; skip types in generated code via
`ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None)`; records are `INamedTypeSymbol`s
with `IsRecord` true and must be included; compiler-generated closure and iterator types are created
during lowering, after analysis, so they never reach a symbol action.

This is the rule most likely to be a disaster in a consumer's codebase — their code is full of
`internal` types by design. It is the clearest case for `isEnabledByDefault: false`, or for keeping
it in a repo-local analyzer that is never packed.

### 3.4 A class with behaviour has no properties (rule 11)

`SymbolKind.NamedType`. If `!symbol.IsRecord` and `symbol.TypeKind == TypeKind.Class` and
`symbol.GetMembers().OfType<IPropertySymbol>()` contains anything whose
`IsImplicitlyDeclared` is false, report — on the property's location, not the type's.

Pitfalls: an explicit interface implementation of a property the role requires (allow when
`ExplicitInterfaceImplementations` is non-empty, or when `IsImplicitlyDeclared`); indexers are
`IPropertySymbol` with `IsIndexer` true and should probably be reported too; records' positional
parameters generate properties but `IsRecord` already excludes them; a class with a primary
constructor does *not* generate properties, so `Rechecked(Func<bool> condition)` is clean.

Related existing rules that cover part of the same ground as *build* errors: CA1051, CA2227, CA1819 —
see §4.3.

### 3.5 No field is written after construction (rule 13, *Nothing Changes*)

Two complementary checks:

1. **Fields must be `readonly`.** `SymbolKind.Field`: report when `!IsReadOnly && !IsConst &&
   !IsStatic`. Already available as **IDE0044** (§4.3).
2. **No assignment to own state outside a constructor.** `RegisterOperationAction` with
   `OperationKind.SimpleAssignment`; from the `ISimpleAssignmentOperation`, test whether `Target` is
   an `IFieldReferenceOperation`/`IPropertyReferenceOperation` whose member's `ContainingType` equals
   the enclosing type, and whether the enclosing symbol is a constructor. `IOperation` is the right
   level here because it normalises compound assignment, `++`, `ref` assignment and tuple
   deconstruction into the same shape, which raw syntax does not.

Pitfalls: `init` accessors run outside the constructor but are legitimate for records; `ref`
parameters and `out` arguments assign without a `SimpleAssignment` node (handle
`OperationKind.Argument` with `ArgumentKind` `out`); static initialisers; `[ThreadStatic]`.
`IOperation` is still marked unstable in Roslyn's own API surface, so pin a Roslyn version.

### 3.6 Naming = result (rule 6, *Naming Rules*)

Deterministic parts, as a `SymbolKind.NamedType` check on the type name:

- a leading predicate: `Is`, `Has`, `Needs`, `Should`, `Can`, `Must` followed by an upper-case
  letter — catches `IsValid`, `NeedsEvaluation`;
- a leading imperative verb from a word list — catches `StorePost`, `HandleX`, `Validate`.

What it cannot do: tell `Cases` (a correct plural noun) from `Stores` (a verb), or know that
`Settled` and `Drained` are results while `Drain` would not be. A word list is the whole design;
keep it in the analyzer's own `.editorconfig` options so a consumer can extend it. This is the rule
to ship as a `Warning`, never as an error.

### 3.7 Smarts only wrap (rule 14, *Smarts*)

The library's convention is `public static partial class XSmarts` with extension methods
([src/Eluvion/Craft/CraftSmarts.cs](../../src/Eluvion/Craft/CraftSmarts.cs) and the four siblings).

Design: `RegisterOperationBlockStartAction`, filtered to methods whose containing type is a static
class whose name ends in `Smarts` (or which carries a marker attribute — better than a name
convention for consumers). Then walk the block's operations and report any invocation of a
denylisted member: `ISeed.Yield`, `ICraft.Yield`, `IEffect.Act`, `ITrigger.Fire`, `IFlow.Yield`,
`IScalar.Value`, plus any `OperationKind.Await` and any `OperationKind.Loop` /
`foreach`-over-enumerable.

The guide's Correct and Incorrect examples fall on the right sides of exactly this check: calling
`origin.Trigger(new AsTrigger(trigger))` is an invocation of a chaining method (allowed), while
`new AsSeed<T>(scalar.Value())` invokes `IScalar<T>.Value` (reported).

Pitfalls: a smart that calls a *private* helper which then reads a value is a false negative without
interprocedural analysis; LINQ lazily enumerating does not read anything until the chain yields, so
flagging every LINQ call would be a false positive; resolving `IScalar<T>.Value` requires the Tonga
reference to be present, so guard with `GetTypeByMetadataName` in the compilation-start action.

### 3.8 No casting (rule 15)

Two layers:

- **Syntax**, cheap and obvious: `SyntaxNodeAnalysisContext` with `SyntaxKind.CastExpression` and
  `SyntaxKind.AsExpression`. This alone catches all eight live violations in `SeedSwitch.cs`.
- **Semantic**, if the rule is meant to cover every narrowing: `RegisterOperationAction` with
  `OperationKind.Conversion` and a test on `IConversionOperation.Conversion.IsExplicit` (or
  `IsUserDefined`). This also sees explicit conversions introduced by generic inference that have no
  cast syntax.

Pitfalls: implicit upcasts are not violations and the operation-level check must not report them;
`is`/`is pattern` type tests are arguably casts and the rule does not say (`SyntaxKind.IsExpression`,
`SyntaxKind.IsPatternExpression` are the kinds if they should be); the `!`
null-forgiving operator is `SyntaxKind.SuppressNullableWarningExpression`, not a conversion;
`Unsafe.As<T>` evades both layers.

### 3.9 A test class has no members; one assert per test (*Tests*)

"Test class" is deterministic: a type with at least one member carrying `Xunit.FactAttribute` or
`Xunit.TheoryAttribute` (resolve both with `GetTypeByMetadataName`, do not match on name).

- **No members.** `RegisterSymbolStartAction(…, SymbolKind.NamedType)` or a plain symbol action:
  report every declared member that is not a `[Fact]`/`[Theory]` method and not implicitly
  declared — fields, properties, non-test methods, nested types (`GetTypeMembers()`).
  Pitfalls: xunit's own `IClassFixture<T>` constructor injection and `ITestOutputHelper` would be
  reported; `IAsyncLifetime` implementations too. The guide's rule is absolute, so that is arguably
  correct, but it is the reason this rule belongs to the test project only — scope it with an
  `.editorconfig` section (`[tests/**.cs]`), which the
  [configuration-files precedence](https://learn.microsoft.com/en-us/dotnet/fundamentals/code-analysis/configuration-options)
  rules support.
- **One assert per test.** `RegisterOperationBlockStartAction` on `[Fact]`/`[Theory]` methods; count
  `IInvocationOperation`s whose `TargetMethod.ContainingType` is `Xunit.Assert`; report the second
  and later ones. False negatives: an assert inside a lambda passed to `Assert.Collection`, or
  inside a local function — the operation block does include nested lambda bodies, so in practice
  this mostly holds; an assert in a helper method is impossible because helpers are banned by the
  rule above.

### 3.10 No variable that is used only once (*Tests*)

`RegisterOperationBlockStartAction`: collect every `ILocalSymbol` declared in the block
(`OperationKind.VariableDeclarator`) and every `ILocalReferenceOperation`, then report a local with
exactly one reference. Register a `RegisterOperationBlockEndAction` to do the reporting, so the whole
block has been seen.

Pitfalls: `out var` and pattern variables are locals with one reference by construction; `using`
declarations and `foreach` variables must be excluded; a local that exists only to pin a type
(`IScalar<int> scalar = new AsScalar<int>(42);`) is exactly what the guide's Incorrect example shows,
so reporting it is correct here but would be wrong in general code. Scope to tests.

---

## 4. Already enforceable without a custom analyzer

### 4.1 "No null" — nullable reference types

`<Nullable>enable</Nullable>` turns the nullability warnings on; to make them fail the build:

```xml
<PropertyGroup>
  <Nullable>enable</Nullable>
  <WarningsAsErrors>$(WarningsAsErrors);nullable</WarningsAsErrors>
</PropertyGroup>
```

On the spelling — the question of whether `Nullable` is still current: the docs use both.
[Compiler Options — errors and warnings](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/compiler-options/errors-warnings)
writes "`The set of all nullability warnings can be specified with the **Nullable** shorthand`" under
`TreatWarningsAsErrors` and "you can also specify the string `nullable`" under `WarningsAsErrors`,
with the example `<WarningsAsErrors>0219;CS0168;nullable</WarningsAsErrors>`.
**[probe]** Both spellings work: with `<Nullable>enable</Nullable>` and either
`<WarningsAsErrors>Nullable</WarningsAsErrors>` or `<WarningsAsErrors>nullable</WarningsAsErrors>`,
`public static string Give() => null;` produced `error CS8603` and `dotnet build` exited 1.
Prefer the lower-case `nullable`, and always append to `$(WarningsAsErrors)`.

This is the single highest-value change available: it is one property pair, it covers rule 2 better
than any custom analyzer could, and `src/Eluvion/Eluvion.csproj` currently has
`<Nullable>disable</Nullable>` — a fact the README already admits under "What's missing".

### 4.2 "Never name a class after a namespace" — CA1724

[CA1724: Type names should not match namespaces](https://learn.microsoft.com/en-us/dotnet/fundamentals/code-analysis/quality-rules/ca1724) —
category Naming, "Enabled by default in .NET 10: No", "Enabled by default in .NET 11: No", fix is
breaking. Cause: "A type name matches a referenced namespace name that has one or more externally
visible types. The name comparison is case-insensitive."

The implementation
([TypeNamesShouldNotMatchNamespaces.cs](https://github.com/dotnet/roslyn-analyzers/blob/b47230ca1e40c844d733a2f32d2bf6010f9eeb73/src/NetAnalyzers/Core/Microsoft.CodeQuality.Analyzers/ApiDesignGuidelines/TypeNamesShouldNotMatchNamespaces.cs))
walks `compilation.GlobalNamespace`, keeps only namespaces that contain an externally visible type,
and builds a map from each *namespace component* to the namespace it came from — so a type named
after any component of any namespace in the compilation is reported, the project's own namespaces
included. That is exactly the rule the guide states.

**[probe]** With `dotnet_diagnostic.CA1724.severity = error` and

```csharp
namespace Eluvion.Reversible
{
    public interface IReversible { }
    public sealed class Reversible : IReversible { }
}
```

the build failed with:

> `error CA1724: The type name Reversible conflicts in whole or in part with the namespace name 'Eluvion.Reversible'. Change either name to eliminate the conflict.`

`AsReversible` is not reported: despite the "in whole or in part" wording, the implementation
compares the whole type name against namespace components. CA1724 therefore implements the guide's
rule with no custom code — it just has to be enabled and raised to `error`.

### 4.3 Immutability and visible state — existing CA/IDE rules

**[probe]** All of the following produced build **errors** when set to `error` in `.editorconfig`
(with `<EnforceCodeStyleInBuild>true</EnforceCodeStyleInBuild>` for the IDE rule):

| Rule | What it catches | Covers which guide rule |
| --- | --- | --- |
| **CA1051** Do not declare visible instance fields | `public int Count;` | *Nothing Changes* / no visible state |
| **CA2227** Collection properties should be read only | `public List<int> Items { get; set; }` | *Nothing Changes* |
| **CA1819** Properties should not return arrays | `public int[] Numbers { get; }` | *Nothing Changes* |
| **IDE0044** Add readonly modifier | `private int seen = 1;` | rule 13, check 1 |
| **CA1852** Seal internal types | `internal class NotSealed { }` | the USECASE_DESIGN checklist's "the class is `sealed`" — partially |

For the checklist item "the class is `sealed`", note that CA1852 only seals *internal* types, so it
does nothing for Eluvion, where every class is public. A "sealed unless it is an envelope" rule would
need a custom analyzer; it is a **Full** check — `symbol.IsSealed || symbol.IsAbstract || name ends
in "Envelope"` — if the repo wants it.

No existing rule covers rules 1, 3, 4, 5, 7, 10, 12, 14, 15 or the *Smarts*/*Tests* sections.

### 4.4 Requirements the analyzer project itself must satisfy

**[probe]** Building the probe analyzer against `Microsoft.CodeAnalysis.Analyzers 3.11.0` surfaced
both of these immediately:

- **RS2008** — `warning RS2008: Enable analyzer release tracking for the analyzer project containing rule 'ELU0001'`.
  Satisfied by two additional files, per
  [ReleaseTrackingAnalyzers.Help.md](https://github.com/dotnet/roslyn-analyzers/blob/b47230ca1e40c844d733a2f32d2bf6010f9eeb73/src/Microsoft.CodeAnalysis.Analyzers/ReleaseTrackingAnalyzers.Help.md):
  `AnalyzerReleases.Shipped.md` and `AnalyzerReleases.Unshipped.md`, registered as

  ```xml
  <ItemGroup>
    <AdditionalFiles Include="AnalyzerReleases.Shipped.md" />
    <AdditionalFiles Include="AnalyzerReleases.Unshipped.md" />
  </ItemGroup>
  ```

  The format is a `## Release <version>` heading, then `### New Rules` / `### Removed Rules` /
  `### Changed Rules` tables with columns `Rule ID | Category | Severity | Notes`. "Note that each
  analyzer project that contributes an assembly to the analyzer NuGet package would require these
  additional files." Entries move from Unshipped to a new Shipped release at each package release.
  Changing a rule's *default severity* is itself a tracked change — relevant if Eluvion ever flips a
  rule from `Warning` to `Error`.
- **RS1041** — `warning RS1041: This compiler extension should not be implemented in an assembly with target framework '.NET 9.0'. References to other target frameworks will cause the compiler to behave unpredictably.`
  Target `netstandard2.0` for the real analyzer project. (The probe used `net9.0` deliberately,
  because the sandbox had no `NETStandard.Library` package cached.)

One more trap found in passing: the probe's first attempt referenced
`Microsoft.CodeAnalysis.CSharp 4.14.0` while the SDK's compiler was 4.12, and the build emitted
`warning CS9057: The analyzer assembly … references version '4.14.0.0' of the compiler, which is
newer than the currently running version '4.12.0.0'` — **and silently ran no analysis at all**. An
analyzer must be built against the *oldest* Roslyn it is meant to support, or multi-target with the
`analyzers/dotnet/roslyn<version>/cs` layout.

---

## 5. Recommended shape, in one block

Everything above points at one configuration:

- One analyzer project, `netstandard2.0`, referencing `Microsoft.CodeAnalysis.CSharp` at the oldest
  supported version with `PrivateAssets="all"`, plus `Microsoft.CodeAnalysis.Analyzers`, plus the
  two `AnalyzerReleases` files.
- Packed into the **Eluvion** package at `analyzers/dotnet/cs/`, so library users get it without a
  second reference. (Requires restoring the pack metadata lost in merge `0212cdf` first.)
- Every rule `isEnabledByDefault: false`, `DefaultSeverity` `Warning`, **never** `NotConfigurable`.
- The repo's own `.editorconfig` raises the rules it wants to `error`; the README documents the same
  block for consumers. `.editorconfig` sections scope the test rules to `tests/**`.
- CI gets the hard failure for free, because `.editorconfig severity = error` already fails
  `dotnet build` — no `-warnaserror` needed, and `TreatWarningsAsErrors` stays off so a consumer's
  unrelated warnings are their business.
- Independently of any of that: turn nullable on in `src` and add `nullable` to
  `WarningsAsErrors`, and enable CA1724, CA1051, CA2227, CA1819 and IDE0044 as errors. That covers
  rule 2, the namespace half of rule 8, and most of rule 13 with no code to write.

---

## 6. What I could not establish

- **Whether `ExcludeAssets="analyzers"` is *intended* not to work.** The measurement is solid (SDK
  9.0.101, three variants, node reuse off, clean `obj`) and the v9.0.100 source explains it, but I
  found no Microsoft documentation stating the limitation, and no issue or release note tying
  `RestoreEnableAnalyzerAssets` on `dotnet/sdk` main to a shipped SDK version or an opt-in default.
  So "a consumer on a future SDK may be able to exclude the analyzer" is a reading of unreleased
  source, not a documented behaviour.
- **Whether `[SuppressMessage]` defeating `NotConfigurable` is a bug or by design.** The Roslyn
  source and the measurement agree that it does; the `WellKnownDiagnosticTags.NotConfigurable` doc
  comment says it should not. I did not find an issue or a design note resolving the contradiction.
  The recommendation above (do not use the tag) does not depend on which it is.
- **Whether `WarningsAsErrors` with a non-`CS` ID is supported or merely works.** The documentation
  says "This option can be used with all *CS* warnings" and is silent on analyzer IDs. The compiler
  source has no CS-only check and the measurement works, but that is implementation, not contract.
  `.editorconfig severity = error` is the documented path and should be preferred.
- **The scope conflict in rule 4 (No control flow).** The guide bans control flow and then uses `if`
  in its own cardinality example. I could not derive from the documents which reading is intended, so
  the classification states both. This needs a decision before the rule can be written.
- **Rule 1 (No bool) against the library's own API.** `IFact` (from Tonga) is listed in
  *Behaviour And Data* as one of the interfaces to reach for, and its contract is two `bool`-returning
  methods. Whether rule 1 is meant to exempt `IFact` and the `SeedSwitch` overloads, or whether those
  are acknowledged debts, is not stated anywhere I read.
- **Performance.** I did not measure what the cross-file rules (one-interface-per-class, the naming
  rules, the test rules) cost on a large consumer solution. `ReportAnalyzer=true` with
  `-verbosity:detailed` is the documented way to find out.
- **IDE behaviour.** Everything here is about `dotnet build`. I did not check how the rules present
  in Visual Studio or Rider, or whether a `severity = error` rule blocks IDE features.

---

## Probe environment

All **[probe]** results were measured in this worktree on 2026-11-30:

- macOS (Darwin 25.6.0), .NET SDK **9.0.101** (`dotnet --version`), compiler **4.12.0.0** as
  reported by `CS9057`.
- The probe analyzer was built against the SDK's own
  `/usr/local/share/dotnet/sdk/9.0.101/Roslyn/bincore/Microsoft.CodeAnalysis{,.CSharp}.dll`, because
  the sandbox had no network access to nuget.org and only `Microsoft.CodeAnalysis.CSharp 4.14.0` was
  in the local package cache.
- Descriptors used: `ELU0001` (`Error`, configurable), `ELU0002` (`Error`, `NotConfigurable`),
  `ELU0003` (`Warning`, enabled), `ELU0004` (`Warning`, `isEnabledByDefault: false`); all reported on
  `SyntaxKind.PredefinedType` with a `bool` keyword.
- Consumer projects were built with `dotnet build -c Release -nr:false` after deleting `obj` and
  `bin`, with `EnableNETAnalyzers` off except in the CA/IDE probes.
- Package probes used a local folder feed and a redirected `NUGET_PACKAGES`.
- The probe sources are throwaway and live outside the repository; they are not committed.

---

## Reaching the reader: what a diagnostic actually carries

Everything above is about *whether* a build fails. This section is about *what the reader is told when
it does*, and whether that reader can get from the diagnostic to the prose rule behind it. The rules
being enforced live in [DESIGN_GUIDE.md](../../DESIGN_GUIDE.md), which an agent working in this repo
has and an agent working in a consumer's repo does not. The question is which mechanisms carry the
explanation across that boundary.

### The console line, and the one surprise in it

**[probe]** A descriptor with `title`, `messageFormat`, `description` and `helpLinkUri` set to four
distinct strings, reported as an error. Raw `csc`, no MSBuild:

```
Thing.cs(5,16): error ELU9001: MESSAGE9001 the type 'Probed' implements two roles (https://example.invalid/eluvion/rules/ELU9001)
```

And the same descriptor through `dotnet build`:

```
/…/consumer/Thing.cs(5,16): error ELU9001: MESSAGE9001 the type 'Probed' implements two roles (https://example.invalid/eluvion/rules/ELU9001) [/…/consumer/C.csproj]
```

**The help link is in the plain build output.** This is the finding that changes the design, and it is
not what the documentation leads one to expect (see *What the docs say `HelpLinkUri` is for* below). It is the compiler's own text, not a logger
decoration — the raw `csc` line above already has it.

The source owns it.
[`DiagnosticFormatter.Format`](https://github.com/dotnet/roslyn/blob/0cafd59c80ae01a855028d5902e0964710b5b829/src/Compilers/Core/Portable/Diagnostic/DiagnosticFormatter.cs)
appends a fifth field to every diagnostic it formats:

```csharp
return string.Format(formatter, "{0}{1}: {2}: {3}{4}",
                     FormatSourcePath(path, basePath, formatter),
                     FormatSourceSpan(mappedSpan.Span, formatter),
                     GetMessagePrefix(diagnostic),
                     diagnostic.GetMessage(culture),
                     FormatHelpLinkUri(diagnostic));
```

```csharp
private string FormatHelpLinkUri(Diagnostic diagnostic)
{
    var uri = diagnostic.Descriptor.HelpLinkUri;

    if (string.IsNullOrEmpty(uri) || HasDefaultHelpLinkUri(diagnostic))
    {
        return string.Empty;
    }

    return $" ({uri})";
}

internal virtual bool HasDefaultHelpLinkUri(Diagnostic diagnostic) => true;
```

`CommonCompiler.PrintError` is a one-liner over it
([CommonCompiler.cs](https://github.com/dotnet/roslyn/blob/0cafd59c80ae01a855028d5902e0964710b5b829/src/Compilers/Core/Portable/CommandLine/CommonCompiler.cs)):

```csharp
protected virtual void PrintError(Diagnostic diagnostic, TextWriter consoleOutput)
{
    consoleOutput.WriteLine(DiagnosticFormatter.Format(diagnostic, Culture));
}
```

The base `HasDefaultHelpLinkUri` returns `true`, which would suppress every link. The C# override is
what lets analyzer links through
([CSharpDiagnosticFormatter.cs](https://github.com/dotnet/roslyn/blob/0cafd59c80ae01a855028d5902e0964710b5b829/src/Compilers/CSharp/Portable/Errors/CSharpDiagnosticFormatter.cs)):

```csharp
internal override bool HasDefaultHelpLinkUri(Diagnostic diagnostic)
{
    return diagnostic.Descriptor.HelpLinkUri == ErrorFacts.GetHelpLink((ErrorCode)diagnostic.Code);
}
```

and `ErrorFacts.GetHelpLink` is
`$"https://msdn.microsoft.com/query/roslyn.query?appId=roslyn&k=k({GetId(code)})"`
([ErrorFacts.cs](https://github.com/dotnet/roslyn/blob/0cafd59c80ae01a855028d5902e0964710b5b829/src/Compilers/CSharp/Portable/Errors/ErrorFacts.cs)).
So the rule is: *a compiler diagnostic's link is the generated MSDN query link and is suppressed as
noise; any other link is the author's and is printed.* An analyzer diagnostic has `Code == 0`, so its
link never matches `GetHelpLink(0)` and is always printed.

**[probe]** The asymmetry, confirmed by measurement: one `csc` invocation over a file producing
`warning CS0168` and `warning CS8603` alongside the probe rules printed no link on either `CS` line
and printed the link on every `ELU` line.

### Every logger and every verbosity carries it

**[probe]** Same analyzer, same consumer project, SDK 9.0.101. Each row is a clean build after
deleting `obj` and `bin`:

| Invocation | help link in output |
| --- | --- |
| `dotnet build` (console logger, output piped) | yes — once inline, once in the error/warning summary |
| `dotnet build -v q` | yes, twice |
| `dotnet build -v m` | yes, twice |
| `dotnet build -v n` | yes, twice |
| `dotnet build -v d` | yes, twice |
| `dotnet build -tl:off` | yes, twice |
| `dotnet build -tl:on` (terminal logger) | yes, once — the terminal logger prints no summary repeat |
| raw `csc` | yes, once |

There is no verbosity at which the link is dropped and none at which anything extra appears. `-v q`
is not an exception: quiet still prints errors and warnings, link included.

### `title` and `description` never reach a build log at all

**[probe]** Across all eight invocations above, the only descriptor field in the output is
`messageFormat`. The probe's `TITLE9001…` and `DESCRIPTION9001…` markers appear **nowhere** — not at
`-v d`, not in the summary, not under the terminal logger. A reader of `dotnet build` output sees the
rule ID, the formatted message and the link. That is the whole budget.

This matters for design: putting the correction advice in `description` because it is "the long field"
puts it somewhere no build reader will ever look. It exists only in SARIF and in IDE tooling.

### `helpLinkUri` is printed verbatim and is not validated as a URL

**[probe]** A descriptor whose `helpLinkUri` was the non-URL string
`DESIGN_GUIDE.md#one-interface-per-class` produced:

```
/…/consumer/Thing.cs(9,16): warning ELU9005: MESSAGE9005 the type 'Probed' has a non-URL help link (DESIGN_GUIDE.md#one-interface-per-class) [/…/consumer/C.csproj]
```

`FormatHelpLinkUri` interpolates the string and checks nothing else, so the field is a free-text slot
that happens to be rendered in parentheses. **[probe]** RS1015 (below) did not object to it either: with
RS1015 enabled the only descriptor it flagged was the one with a *null* help link, not the one with a
non-URL one. So the field can carry a document-and-anchor pointer rather than a URL — at the cost of
being meaningless to an IDE, which will try to open it, and of putting a non-URI into SARIF's
`helpUri`. Worth knowing; not obviously worth doing.

**[probe]** A descriptor with no `helpLinkUri` prints no parenthesis at all — there is no fallback
link for analyzer diagnostics.

### A newline in `messageFormat` silently eats the rest of the message — and the help link

**[probe]** A `messageFormat` of three paragraphs separated by `\n`. Raw `csc` emits the whole thing,
newlines intact, with the link appended after the *last* line:

```
Thing.cs(6,16): warning ELU9002: MESSAGE9002-PARA1 … same object.
MESSAGE9002-PARA2 To correct this, make the field readonly …
MESSAGE9002-PARA3 The reason is that … MESSAGE9002-END (https://example.invalid/eluvion/rules/ELU9002)
```

Through MSBuild only the first line becomes the diagnostic, because the `Csc` task reconstructs the
event from `csc`'s console text line by line:

```
/…/consumer/Thing.cs(6,16): warning ELU9002: MESSAGE9002-PARA1 The type 'Probed' breaks the rule *Nothing Changes After It Is Built*. A field is written after construction, so two callers can see different states of the same object. [/…/consumer/C.csproj]
```

Everything after the first `\n` is gone — paragraphs two and three, the end marker, **and the help
link**, because the link is appended at the end of a message whose last line the logger never attached
to the diagnostic.

**[probe]** A custom `ILogger` attached with `-logger:` shows where the loss happens. For `ELU9002`
the `WarningRaised` event's `Message` is 187 characters and contains no newline, and paragraphs two
and three arrive separately, as `MessageRaised` events with `Importance = Low` and `Code = null`:

```
[WARNING] code=ELU9002
    Message     = <MESSAGE9002-PARA1 … same object.>
    MessageLen  = 187, contains newline = False
[MESSAGE event] importance=Low code=<(null)> text=<MESSAGE9002-PARA2 To correct this, …>
[MESSAGE event] importance=Low code=<(null)> text=<MESSAGE9002-PARA3 … MESSAGE9002-END (https://example.invalid/eluvion/rules/ELU9002)>
```

`Importance = Low` is why they surface only at detailed verbosity and above, and `Code = null` is why
nothing downstream can associate them with the warning:

| Invocation | paragraphs 2–3 | help link |
| --- | --- | --- |
| `dotnet build`, `-v q` / `-v m` / `-v n` | dropped | dropped |
| `dotnet build -tl:on` | dropped | dropped |
| `dotnet build -v d` | printed as low-importance messages, indented under the warning, with no `warning ELU9002:` prefix and no code of their own | printed, trailing the last of those lines |
| `-p:ErrorLog=` SARIF | intact, newlines preserved | n/a — on the rule object, not the message |

Roslyn's own authoring analyzers say not to do this, and **[probe]** the probe analyzer earned the
warning on exactly the one multi-line descriptor: `RS1032: Define diagnostic message correctly` —
"The diagnostic message should not contain any line return character nor any leading or trailing
whitespaces and should either be a single sentence without a trailing period or a multi-sentences with
a trailing period"
([Microsoft.CodeAnalysis.Analyzers.md](https://github.com/dotnet/roslyn-analyzers/blob/main/src/Microsoft.CodeAnalysis.Analyzers/Microsoft.CodeAnalysis.Analyzers.md)),
category `MicrosoftCodeAnalysisDesign`, `Enabled: True`, severity `Warning`. Treat RS1032 as
load-bearing rather than cosmetic: ignoring it costs the help link as well as the text.

### A long *single-line* message survives intact

**[probe]** A 1 127-character `messageFormat` with no newline, reported as a warning. The console
logger printed it on one 1 297-character line, complete, ending
`…and it ends with the marker MESSAGE9004-END. (https://example.invalid/eluvion/rules/ELU9004)`. The
terminal logger did the same. The custom logger measured the event's `Message` at 1 178 characters —
the 1 130-character rendered message plus the 48-character ` (link)` suffix, i.e. nothing lost. No
truncation, no ellipsis, no inserted wrapping; any wrapping a reader sees is the terminal's and the
text is whole in the stream.

So the message *can* carry the correction advice itself, on one line, at essentially any length. That
is the single highest-bandwidth channel into a plain build log.

### SARIF carries everything — but `/errorlog:` is not how you ask for it

**[probe]** `dotnet build /errorlog:out.sarif` fails before the build starts:

```
MSBUILD : error MSB1001: Unknown switch.
Switch: /errorlog:out.sarif
```

`/errorlog:` is a `csc` switch, not an MSBuild one. The MSBuild property is `ErrorLog`:
`dotnet build -p:ErrorLog=out.sarif`. **[probe]** That writes SARIF **1.0.0** by default;
`-p:ErrorLog="out.sarif%2cversion%3d2.1"` writes 2.1.0 (the escapes are MSBuild's, for `,` and `=`).

SARIF 1.0.0, `runs[0].rules["ELU9001"]`:

```json
{
  "id": "ELU9001",
  "shortDescription": "TITLE9001 A class implements more than one Eluvion interface",
  "fullDescription": "DESCRIPTION9001 One Interface Per Class. A class carries exactly one role. Where a class would carry two, it is two classes. Split the type and compose the halves.",
  "defaultLevel": "error",
  "helpUri": "https://example.invalid/eluvion/rules/ELU9001",
  "properties": { "category": "Eluvion", "isEnabledByDefault": true }
}
```

SARIF 2.1.0, an entry of `runs[0].tool.driver.rules[]`:

```json
{
  "id": "ELU9001",
  "shortDescription": { "text": "TITLE9001 A class implements more than one Eluvion interface" },
  "fullDescription": { "text": "DESCRIPTION9001 One Interface Per Class. …" },
  "defaultConfiguration": { "level": "error" },
  "helpUri": "https://example.invalid/eluvion/rules/ELU9001",
  "properties": { "category": "Eluvion", "executionTimeInSeconds": "0,004", "executionTimeInPercentage": "8" }
}
```

So `title` → `shortDescription`, `description` → `fullDescription`, `helpLinkUri` → `helpUri`, in both
versions. A descriptor with no `helpLinkUri` simply has no `helpUri` key.

The `results[]` entry carries only the formatted message, *without* the appended link — the link lives
on the rule object, which is the right shape:

```json
{
  "ruleId": "ELU9001",
  "ruleIndex": 0,
  "level": "error",
  "message": { "text": "MESSAGE9001 the type 'Probed' implements two roles" },
  "locations": [ { "physicalLocation": { … "region": { "startLine": 5, "startColumn": 16 … } } } ]
}
```

**[probe]** And the multi-paragraph message survives in SARIF where it does not survive the console:
the `results[]` message for `ELU9002` contained all three paragraphs with the `\n`s preserved.

### No machine-readable build output short of SARIF carries the link as data

**[probe]** Three checks:

- **Custom MSBuild logger.** A logger built against the SDK's `Microsoft.Build.Framework`, attached
  with `-logger:`, printing `HelpLink` and `HelpKeyword` for every `ErrorRaised` / `WarningRaised`:

  ```
  [ERROR] code=ELU9001
      HelpLink    = <(null)>
      HelpKeyword = <(null)>
      Message     = <MESSAGE9001 the type 'Probed' implements two roles (https://example.invalid/eluvion/rules/ELU9001)>
  ```

  `BuildErrorEventArgs.HelpLink` is **null**, as is `HelpKeyword`. The link exists only as text inside
  `Message`, because the `Csc` task reconstructs the event by parsing `csc`'s console output. The same
  logger showed the multi-paragraph message cut at the first newline, so the truncation above is in
  the event itself, not in a logger's rendering of it.
- **Binary log.** `dotnet build -bl:probe.binlog`, replayed with
  `dotnet msbuild probe.binlog -logger:<the same logger>`, reproduced the event args byte for byte:
  `HelpLink` null, message lengths identical (98, 187, 58, 1 178, 95 characters). A binlog records the
  events, so it inherits both the null `HelpLink` and the truncation. There is nothing in it that a
  console reader does not already have.
- **`-getItem` / `-getProperty`.** These emit JSON for MSBuild items and properties only
  (`-getItem:Compile` returned the `Compile` item list). No diagnostic appears in the JSON at all, and
  the invocation exits 0 even on a project whose build fails. Not a diagnostics channel.

Conclusion, plainly: **SARIF is the only build output in which the help link, the title and the
description exist as separate, addressable fields.** Everywhere else the link is a parenthesis glued
to the end of one line of text, and the title and description do not exist.

### What the docs say `HelpLinkUri` is for

The API reference is thin and names no consumer.
[`DiagnosticDescriptor.HelpLinkUri`](https://learn.microsoft.com/en-us/dotnet/api/microsoft.codeanalysis.diagnosticdescriptor.helplinkuri):
"An optional hyperlink that provides more detailed information regarding the diagnostic." The page has
no Remarks section. The
[constructor page](https://learn.microsoft.com/en-us/dotnet/api/microsoft.codeanalysis.diagnosticdescriptor.-ctor)
describes the parameter as "An optional hyperlink that provides a more detailed description regarding
the diagnostic"; it *does* have Remarks, but they only show a CA1001 example passing an MSDN URL and
advise choosing a unique diagnostic ID. Neither page names a tool that reads the value.

The only *guidance* that states a purpose is Roslyn's own authoring analyzer **RS1015**, "Provide
non-null 'helpLinkUri' value to diagnostic descriptor constructor"
([Microsoft.CodeAnalysis.Analyzers.md](https://github.com/dotnet/roslyn-analyzers/blob/main/src/Microsoft.CodeAnalysis.Analyzers/Microsoft.CodeAnalysis.Analyzers.md)):

> The 'helpLinkUri' value is used to show information when this diagnostic in the error list. Every
> analyzer should have a helpLinkUri specified which points to a help page that does not change over
> time.

Category `MicrosoftCodeAnalysisDocumentation`, `Enabled: False`, severity `Warning`.
**[probe]** It is indeed off by default — the probe analyzer shipped a descriptor with no help link
and heard nothing until `dotnet_diagnostic.RS1015.severity = warning` was set, which then produced
"Consider providing a non-null 'helpLinkUri' to diagnostic descriptor constructor to show information
when this diagnostic appears in the error list".

So the *documented* framing is IDE error lists, and nothing else. The analyzer-authoring walkthroughs
do not mention help links at all:
[Getting started with Roslyn analyzers](https://learn.microsoft.com/en-us/visualstudio/extensibility/getting-started-with-roslyn-analyzers)
is silent on them and speaks of warnings "as you type" and the light bulb;
[Tutorial: Write your first analyzer and code fix](https://learn.microsoft.com/en-us/dotnet/csharp/roslyn-sdk/tutorials/how-to-write-csharp-analyzer-code-fix)
never mentions `helpLinkUri` and describes only squiggles, the Visual Studio Error List and light
bulbs; and
[Overview of .NET source code analysis](https://learn.microsoft.com/en-us/dotnet/fundamentals/code-analysis/overview)
describes severities and command-line builds but no help-link or documentation-URL mechanism.

The command-line behaviour measured above is therefore **undocumented but implemented, and
implemented deliberately** — `FormatHelpLinkUri` plus the C# override is not accidental code. Take it
as reliable for the compiler we pin and worth re-checking on a major SDK bump, the same standing as
the `WarningsAsErrors`-with-an-analyzer-ID finding in §1.2. The one piece of RS1015's advice to follow
without reservation: *a help page that does not change over time* — the link is baked into shipped
binaries and shipped build logs.

### Shipping the prose: where a Markdown file in the package lands

**[probe]** A package `Elu.Docs 1.0.0` was built carrying the same Markdown three ways —
`PackageReadmeFile`, a plain `None`/`Pack` item, and `contentFiles` — then restored into a consumer
project from a local folder feed with `NUGET_PACKAGES` redirected:

```
lib/net9.0/Elu.Docs.dll
README.md                                   <- PackageReadmeFile
docs/DESIGN_GUIDE.md                        <- <None Include="…" Pack="true" PackagePath="docs/" />
contentFiles/any/any/CONTENTFILE_GUIDE.md   <- <None Include="…" Pack="true" PackagePath="contentFiles/any/any/" />
```

After restore, all three are extracted verbatim into the global-packages folder, at
`<global-packages>/<id lowercased>/<version>/<path inside the package>`. The measured absolute paths,
with the probe's redirected root:

```
/tmp/claude-501/reach/gp2/elu.docs/1.0.0/README.md
/tmp/claude-501/reach/gp2/elu.docs/1.0.0/docs/DESIGN_GUIDE.md
/tmp/claude-501/reach/gp2/elu.docs/1.0.0/contentFiles/any/any/CONTENTFILE_GUIDE.md
```

**[probe]** On this machine `dotnet nuget locals global-packages --list` reports
`/Users/meerow/.nuget/packages/`, so for Eluvion the default would be
`$HOME/.nuget/packages/eluvion/<version>/docs/DESIGN_GUIDE.md`. Note the lower-cased package-id
directory.

Does anything in the consumer's own tree point at it? **[probe]** Grepping the consumer project for
the three filenames hits exactly two files, both generated, both under `obj`:
`obj/project.assets.json` and `obj/K.csproj.nuget.g.props`. Nothing in `bin`, nothing in the hand-written
source tree. The difference between the three mechanisms is what those two generated files say:

- **`PackageReadmeFile` and a plain `None`/`PackagePath="docs/"` item** appear only in
  `obj/project.assets.json`, as entries in a flat per-package inventory:

  ```json
  "Elu.Docs/1.0.0": {
    "type": "package",
    "path": "elu.docs/1.0.0",
    "files": [ ".nupkg.metadata", "README.md", "contentFiles/any/any/CONTENTFILE_GUIDE.md",
               "docs/DESIGN_GUIDE.md", "elu.docs.1.0.0.nupkg.sha512", "elu.docs.nuspec",
               "lib/net9.0/Elu.Docs.dll" ]
  }
  ```

  No MSBuild item is created, nothing is copied anywhere, and `dotnet build -getItem:…` shows no item
  carrying them. The path is relative — but the same file names the root it is relative to, in
  `packageFolders` (`{"/tmp/claude-501/reach/gp2": {}}`), so the absolute path *is* derivable from
  `obj/project.assets.json` alone. A reader who knows to look there does not need to know the cache
  convention; a reader who does not know to look there has no pointer from the source tree at all.
- **`contentFiles`** additionally produces a real MSBuild item in the consumer's auto-generated
  `obj/<project>.nuget.g.props`, with the absolute path spelled out. **[probe]** Which item type it is
  follows the packed `buildAction`, and the default is *not* `Content`: a `<None>` item packed into
  `contentFiles/any/any/` with no `BuildAction` metadata yields `buildAction="None"` in the nuspec and
  a `<None>` item in the consumer, visible as `-getItem:None`:

  ```xml
  <None Include="$(NuGetPackageRoot)/elu.docs/1.0.0/contentFiles/any/any/CONTENTFILE_GUIDE.md"
        Condition="Exists('…')">
    <NuGetPackageId>Elu.Docs</NuGetPackageId>
    <NuGetItemType>None</NuGetItemType>
    <Pack>false</Pack>
    <Private>False</Private>
    <Link>CONTENTFILE_GUIDE.md</Link>
  </None>
  ```

  Adding `BuildAction="Content"` to the packed item yields `buildAction="Content"` in the nuspec and a
  `<Content>` item in the consumer, confirmed by `dotnet build -getItem:Content` with `FullPath`
  resolved into the cache and `DefiningProjectFullPath` pointing at `obj/K3.csproj.nuget.g.props`.
  **[probe]** Either way the file is **not** copied to `bin`: `copyToOutput` stayed `false` in
  `project.assets.json` even with `CopyToOutput="true"` on the packed item, which `dotnet pack` did not
  carry into the nuspec. `Pack=false` keeps it out of the consumer's own package, and `Link` means an
  IDE shows it at the consumer's project root.

So `contentFiles` is the only one of the three that puts an absolute path to the rule text into a file
the consumer's own build reads, and the only one an IDE surfaces in the project tree. The cost is that
it is intrusive: it adds an item to *every* project referencing the package. `PackageReadmeFile` buys
the nuget.org gallery rendering and nothing local. `PackagePath="docs/"` buys a file on disk and an
inventory entry, nothing more.

### What this means for the two readers

For **an agent in this repo**: nothing is needed. It has `DESIGN_GUIDE.md`. The diagnostic only has to
identify which rule broke, and the ID plus a short message does that. A help link pointing at the
repo's own docs is redundant locally but costs nothing.

For **an agent in a consumer's repo**, which has the package and not the guide, the ranking that falls
out of the measurements is:

1. **Put the correction advice in `messageFormat`, on one line.** It is the only descriptor field that
   reaches a plain `dotnet build` log, and it survives there intact at over a thousand characters. One
   line, no `\n` — RS1032 is right, and a newline costs the help link as well as the text.
2. **Set `helpLinkUri` to a stable public URL.** It is appended to every console line at every
   verbosity by both loggers, so a reader who only sees build output can still get to the prose. This
   is the mechanism that actually crosses the package boundary, and it is the one the documentation
   does not advertise.
3. **Ship the guide in the package via `contentFiles`** if the rule text should be readable offline and
   discoverable from the project rather than from a cache convention; via `PackagePath="docs/"` if a
   file on disk plus a documented path is enough.
4. **Treat `title` and `description` as SARIF/IDE-only.** Write them, because SARIF and IDEs use them,
   but never let them be the only place an explanation lives.
5. **Recommend `-p:ErrorLog=` in CI** where a tool, not a human, consumes the result. It is the only
   output with the link, title and description as structured fields.

### Additions to "what I could not establish"

- **Whether the console help link is contractual.** The behaviour is measured, and `FormatHelpLinkUri`
  plus the C# override explain it, but no Microsoft documentation describes it; every page that
  mentions `helpLinkUri` frames it as the IDE error list. Same standing as the
  `WarningsAsErrors`-with-an-analyzer-ID finding: implementation, not contract.
- **Whether anything other than an IDE, `csc`'s console output and a SARIF consumer reads
  `HelpLinkUri`.** No documented consumer was found beyond "the error list".
- **Whether GitHub code scanning uses SARIF `helpUri`.** Its
  [SARIF support page](https://docs.github.com/en/code-security/code-scanning/integrating-with-code-scanning/sarif-support-for-code-scanning)
  documents rule help as `help.text` (required) and `help.markdown` (recommended, "displayed instead
  of `help.text`" when present), and its `reportingDescriptor` table does not list `helpUri` at all —
  which is the one field Roslyn writes. The same table caps `shortDescription.text` and
  `fullDescription.text` at 1 024 characters. Whether code scanning falls back to `helpUri` was not
  established, and no upload was attempted. If CI ever uploads Eluvion's SARIF to code scanning, this
  needs measuring.
- **Whether `PackageReadmeFile` is surfaced by any local tooling.** Only its on-disk path was measured.
  Whether `dotnet` or an IDE ever shows a restored package's README locally was not tested; the gallery
  rendering on nuget.org is its documented purpose.
- **Whether a very long message has a limit above ~1.2 kB.** 1 127 characters of `messageFormat`
  survived; no larger size was tried, and no limit was found in the source. "Essentially any length"
  above is an extrapolation from one data point.
- **IDE presentation of any of this** is still unmeasured, as §6 already notes. In particular, whether
  an IDE renders a non-URL `helpLinkUri` gracefully was not tested.

### Probe environment, addendum

Measured in `$TMPDIR` on 2026-11-30, same machine and SDK as the
[Probe environment](#probe-environment) above (SDK 9.0.101).

- Unlike the probes in §1–§4, the analyzer here is a true `netstandard2.0` project referencing
  `Microsoft.CodeAnalysis.CSharp` **4.12.0** and `Microsoft.CodeAnalysis.Analyzers` 3.11.0 as
  `PackageReference`s, so the compiler-version trap of §4.4 does not apply: no `CS9057` appeared, RS1041
  did not fire, and analysis demonstrably ran. RS2008 was satisfied with `AnalyzerReleases.Shipped.md`
  and `AnalyzerReleases.Unshipped.md` as `AdditionalFiles`.
- NuGet's own client cannot reach the network in this sandbox — `dotnet restore` fails with `NU1301`
  and "The type initializer for 'System.Net.CookieContainer' threw an exception. GetDomainName: -1" —
  although `curl` to `api.nuget.org` succeeds. The dependency closure of the three packages above (91
  `.nupkg` files, resolved by walking each nuspec's dependency lower bounds) was therefore downloaded
  with `curl` into a local folder feed, and every probe restored from that feed with `<clear />` in
  `nuget.config`.
- Descriptors: `ELU9001` (`Error`, help link, four distinct strings), `ELU9002` (`Warning`,
  three-paragraph `messageFormat` joined with `\n`, help link), `ELU9003` (`Warning`, **no** help link),
  `ELU9004` (`Warning`, 1 127-character single-line `messageFormat`, help link), `ELU9005` (`Warning`,
  non-URL help link). Each fires on a distinct `SyntaxKind.PredefinedType` keyword — `bool`, `byte`,
  `short`, `long`, `float` — in one five-method consumer class.
- Consumer builds were `dotnet build -c Release -nr:false` after deleting `obj` and `bin`, with
  `EnableNETAnalyzers=false` and `AnalysisLevel=none` so that only the probe rules reported. The
  analyzer was attached with a direct `<Analyzer Include="…Analyzer.dll" />` item for the console,
  SARIF and logger probes, and through a restored package only for the packaging probe.
- Raw-`csc` probes invoked `/usr/local/share/dotnet/sdk/9.0.101/Roslyn/bincore/csc.dll` directly with
  `-analyzer:` and the `Microsoft.NETCore.App.Ref 9.0.0` reference assemblies.
- The custom logger was a `net9.0` `ILogger` referencing the SDK's own
  `Microsoft.Build.Framework.dll` and `Microsoft.Build.Utilities.Core.dll` with `<Private>false</Private>`.
- The package probe used a second local folder feed and a `NUGET_PACKAGES` redirected into
  `$TMPDIR`, so the measured absolute paths carry that root rather than `$HOME/.nuget/packages`; the
  layout below the root is the cache's own, and the default root was read from
  `dotnet nuget locals global-packages --list`.
- All probe sources are throwaway, live outside the repository, and are not committed.
