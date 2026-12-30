using Eluvion;
using Orders.UseCases;
using Tonga.Enumerable;

namespace Orders.Tests.Readme;

/// <summary>Names of all cases that the use cases of Orders can yield.</summary>
public sealed class UseCaseOutcomes() : EnumerableEnvelope<string>(() =>
    typeof(OrderById).Assembly
        .GetTypes()
        .Where(declared =>
            declared.Namespace == typeof(OrderById).Namespace
        ).SelectMany(useCase => useCase.GetInterfaces())
        .Where(contract =>
            contract.IsGenericType
            && contract.GetGenericTypeDefinition() == typeof(IUseCase<,>)
        ).SelectMany(useCase =>
            useCase.GetGenericArguments()[1]
                .GetGenericArguments()
        ).Select(outcome => outcome.Name)
);
