# Eluvion.Pictures

A picture of each run of an [Eluvion](https://github.com/Meerownymous/Eluvion) use case, written by the test that runs it. The tool [Eluvion.Pictures.Tool](https://www.nuget.org/packages/Eluvion.Pictures.Tool) runs the tests and draws their pictures as pages.

We add it to the test project:

```bash
dotnet add package Eluvion.Pictures
```

## A test names its run

As a developer, I want to see which outcome of a use case still lacks a test.

`Pictured`, of the namespace `Eluvion.Pictures`, gives a name to the run that follows it in the test. The rest of the test stays as it was:

```csharp
using var picture =
    new Pictured("Refuses more pieces than the stock has");
```

`Pictured` writes its picture into the folder that the variable `ELUVION_PICTURES` names. Where the variable is not set, the test runs as before and writes nothing.

[A test pictures every outcome](https://github.com/Meerownymous/Eluvion/blob/main/README.md#a-test-pictures-every-outcome) shows the pages for a small shop. [ADR 0003](https://github.com/Meerownymous/Eluvion/blob/main/docs/adr/0003-a-watched-run-reaches-its-steps-unasked.md) says how a run reaches its steps without a parameter on each.
