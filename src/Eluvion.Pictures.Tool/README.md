# Eluvion.Pictures.Tool

The tool `eluvion-pictures` runs the tests of an app and draws each [Eluvion](https://github.com/Meerownymous/Eluvion) use case they reached. The tests name their runs with `Pictured`, from the package [Eluvion.Pictures](https://www.nuget.org/packages/Eluvion.Pictures).

We install it once in the root of our project:

```bash
dotnet tool install Eluvion.Pictures.Tool --create-manifest-if-needed
```

## A page shows each use case

As a developer, I want to see which outcome of a use case still lacks a test.

The tool reads the use cases, each a class on `UseCaseEnvelope`, from the sources of the app and their runs from the tests:

```bash
dotnet eluvion-pictures --app <app folder> \
    --tests <test project> --out pictures
```

It writes three pages for each use case into `pictures`: its shapes, its depth and its flow. The page `pictures/index.html` lists the use cases and marks each outcome a test reached. Where a use case makes two classes of one name, its shapes show only the first whose base is an envelope.

[A test pictures every outcome](https://github.com/Meerownymous/Eluvion/blob/main/README.md#a-test-pictures-every-outcome) shows the pages for a small shop, and [A test for each outcome](https://github.com/Meerownymous/Eluvion/blob/main/docs/usecase-design.md#a-test-for-each-outcome) walks through its tests.
