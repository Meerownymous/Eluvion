# Eluvion.Pictures.Tool

The tool `eluvion-pictures` runs the tests of an app and draws each [Eluvion](https://github.com/Meerownymous/Eluvion) use case that they reached. The tests name their runs with `Pictured` from the package [Eluvion.Pictures](https://www.nuget.org/packages/Eluvion.Pictures).

We install it once in the root of our project:

```bash
dotnet tool install Eluvion.Pictures.Tool --create-manifest-if-needed
```

## A page shows each use case

As a developer, I want to see which outcome of a use case still has no test.

The tool finds the use cases in the source code of the app: each is a class based on `UseCaseEnvelope`. It gets their runs from the tests:

```bash
dotnet eluvion-pictures --app <app folder> \
    --tests <test project> --out pictures
```

It writes three pages for each use case into `pictures`: its shapes, its depth and its flow. The page `pictures/index.html` lists the use cases and marks each outcome that a test reached. If a use case creates two classes with the same name, its shapes only show the first one that is based on an envelope.

[A test pictures every outcome](https://github.com/Meerownymous/Eluvion/blob/main/README.md#a-test-pictures-every-outcome) shows the pages for a small shop, and [A test for each outcome](https://github.com/Meerownymous/Eluvion/blob/main/docs/usecase-design.md#a-test-for-each-outcome) walks through its tests.
